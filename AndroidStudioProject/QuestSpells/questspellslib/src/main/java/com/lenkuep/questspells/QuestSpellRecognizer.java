package com.lenkuep.questspells;

import android.app.Activity;
import android.os.Handler;
import android.os.Looper;
import android.util.Log;

import com.unity3d.player.UnityPlayer;

import java.io.BufferedReader;
import java.io.File;
import java.io.FileOutputStream;
import java.io.FileReader;
import java.io.InputStream;
import java.util.HashSet;
import java.util.Locale;
import java.util.Set;

import edu.cmu.pocketsphinx.Hypothesis;
import edu.cmu.pocketsphinx.RecognitionListener;
import edu.cmu.pocketsphinx.SpeechRecognizer;
import edu.cmu.pocketsphinx.SpeechRecognizerSetup;

public class QuestSpellRecognizer implements RecognitionListener {
    private static final String TAG = "QuestSpellRecognizer";
    private static final String SEARCH_NAME = "spells_kws";

    private final Activity activity;
    private final String unityReceiverObjectName;

    private String dictionaryPath;
    private String keywordFilePath;

    private SpeechRecognizer recognizer;
    private boolean isReady = false;

    private boolean isInSpeech = false;
    private String matchedSpellThisUtterance = null;

    private final Set<String> knownSpells = new HashSet<>();

    public QuestSpellRecognizer(
            Activity activity,
            String unityReceiverObjectName,
            String dictionaryPath,
            String keywordFilePath
    ) {
        this.activity = activity;
        this.unityReceiverObjectName = unityReceiverObjectName;
        this.dictionaryPath = dictionaryPath;
        this.keywordFilePath = keywordFilePath;

        logToUnity("QuestSpellRecognizer constructed");
        initRecognizerAsync();
    }

    private void initRecognizerAsync() {
        new Thread(() -> {
            try {
                logToUnity("Initializing PocketSphinx...");

                File baseDir = new File(activity.getFilesDir(), "pocketsphinx");
                if (!baseDir.exists() && !baseDir.mkdirs()) {
                    throw new RuntimeException("Could not create base dir: " + baseDir.getAbsolutePath());
                }

                copyAssetDir("acoustic-model/en-us-ptm", new File(baseDir, "acoustic-model/en-us-ptm"));

                File acousticModel = new File(baseDir, "acoustic-model/en-us-ptm");
                File dictionary = new File(dictionaryPath);
                File kws = new File(keywordFilePath);

                if (!dictionary.exists()) {
                    throw new RuntimeException("Dictionary not found: " + dictionary.getAbsolutePath());
                }

                if (!kws.exists()) {
                    throw new RuntimeException("Keyword file not found: " + kws.getAbsolutePath());
                }

                loadKnownSpells(kws);

                recognizer = SpeechRecognizerSetup.defaultSetup()
                        .setAcousticModel(acousticModel)
                        .setDictionary(dictionary)
                        .getRecognizer();

                recognizer.addListener(this);
                recognizer.addKeywordSearch(SEARCH_NAME, kws);

                resetUtteranceState();
                isReady = true;

                logToUnity("PocketSphinx initialized");
                startListening();
            } catch (Exception e) {
                errorToUnity("Init failed: " + e.getMessage());
                Log.e(TAG, "Init failed", e);
            }
        }).start();
    }

    public void reloadSpellFiles(String newDictionaryPath, String newKeywordFilePath) {
        this.dictionaryPath = newDictionaryPath;
        this.keywordFilePath = newKeywordFilePath;

        runOnMainThread(() -> {
            try {
                stopRecognizerInternal();
                knownSpells.clear();
                resetUtteranceState();
                isReady = false;

                logToUnity("Reloading spell files...");
                initRecognizerAsync();
            } catch (Exception e) {
                errorToUnity("reloadSpellFiles failed: " + e.getMessage());
                Log.e(TAG, "reloadSpellFiles failed", e);
            }
        });
    }

    public void startListening() {
        runOnMainThread(() -> {
            if (!isReady || recognizer == null) {
                logToUnity("Recognizer not ready yet");
                return;
            }

            try {
                recognizer.stop();
                recognizer.startListening(SEARCH_NAME);
                logToUnity("Listening started");
            } catch (Exception e) {
                errorToUnity("startListening failed: " + e.getMessage());
                Log.e(TAG, "startListening failed", e);
            }
        });
    }

    public void stopListening() {
        runOnMainThread(() -> {
            try {
                if (recognizer != null) {
                    recognizer.stop();
                }
                resetUtteranceState();
                logToUnity("Listening stopped");
            } catch (Exception e) {
                errorToUnity("stopListening failed: " + e.getMessage());
                Log.e(TAG, "stopListening failed", e);
            }
        });
    }

    public void shutdown() {
        runOnMainThread(() -> {
            try {
                stopRecognizerInternal();
                knownSpells.clear();
                resetUtteranceState();
                isReady = false;
                logToUnity("Shutdown called");
            } catch (Exception e) {
                errorToUnity("shutdown failed: " + e.getMessage());
                Log.e(TAG, "shutdown failed", e);
            }
        });
    }

    private void stopRecognizerInternal() {
        try {
            if (recognizer != null) {
                recognizer.cancel();
                recognizer.shutdown();
                recognizer = null;
            }
        } catch (Exception e) {
            Log.e(TAG, "stopRecognizerInternal failed", e);
        }
    }

    private void resetUtteranceState() {
        isInSpeech = false;
        matchedSpellThisUtterance = null;
    }

    @Override
    public void onBeginningOfSpeech() {
        isInSpeech = true;
        matchedSpellThisUtterance = null;
    }

    @Override
    public void onEndOfSpeech() {
        if (isInSpeech && matchedSpellThisUtterance != null) {
            UnityPlayer.UnitySendMessage(
                    unityReceiverObjectName,
                    "OnSpellRecognized",
                    matchedSpellThisUtterance
            );
        }

        resetUtteranceState();
        restartKeywordSearch();
    }

    @Override
    public void onPartialResult(Hypothesis hypothesis) {
        processHypothesis(hypothesis);
    }

    @Override
    public void onResult(Hypothesis hypothesis) {
        processHypothesis(hypothesis);
    }

    @Override
    public void onError(Exception e) {
        errorToUnity("Recognition error: " + e.getMessage());
        Log.e(TAG, "Recognition error", e);
    }

    @Override
    public void onTimeout() {
        logToUnity("Recognition timeout");
        resetUtteranceState();
        restartKeywordSearch();
    }

    private void processHypothesis(Hypothesis hypothesis) {
        if (!isInSpeech || hypothesis == null) {
            return;
        }

        String rawText = hypothesis.getHypstr();
        if (rawText == null || rawText.trim().isEmpty()) {
            return;
        }

        String normalizedPhrase = sanitizePhrase(rawText);

        if (knownSpells.contains(normalizedPhrase)) {
            matchedSpellThisUtterance = normalizedPhrase;
            return;
        }

        String[] parts = normalizedPhrase.split("\\s+");
        for (String part : parts) {
            String cleaned = sanitizeToken(part);
            if (cleaned.isEmpty()) {
                continue;
            }

            if (knownSpells.contains(cleaned)) {
                matchedSpellThisUtterance = cleaned;
                return;
            }
        }
    }

    private void restartKeywordSearch() {
        runOnMainThread(() -> {
            try {
                if (recognizer == null || !isReady) {
                    return;
                }

                recognizer.stop();
                recognizer.startListening(SEARCH_NAME);
            } catch (Exception e) {
                errorToUnity("restartKeywordSearch failed: " + e.getMessage());
                Log.e(TAG, "restartKeywordSearch failed", e);
            }
        });
    }

    private void loadKnownSpells(File kwsFile) throws Exception {
        knownSpells.clear();

        try (BufferedReader reader = new BufferedReader(new FileReader(kwsFile))) {
            String line;
            while ((line = reader.readLine()) != null) {
                line = line.replace("\uFEFF", "").trim();
                if (line.isEmpty()) {
                    continue;
                }

                int slashIndex = line.indexOf("/");
                String keywordPart = slashIndex >= 0
                        ? line.substring(0, slashIndex).trim()
                        : line.trim();

                String keyword = sanitizePhrase(keywordPart);
                if (!keyword.isEmpty()) {
                    knownSpells.add(keyword);
                }
            }
        }

        logToUnity("Loaded " + knownSpells.size() + " known spells from kws");
    }

    private String sanitizeToken(String token) {
        if (token == null) {
            return "";
        }

        return token
                .replace("\uFEFF", "")
                .trim()
                .toUpperCase(Locale.US)
                .replaceAll("[^A-Z0-9_]", "");
    }

    private String sanitizePhrase(String text) {
        if (text == null) {
            return "";
        }

        return text
                .replace("\uFEFF", "")
                .trim()
                .toUpperCase(Locale.US)
                .replaceAll("[^A-Z0-9\\s_]", "")
                .replaceAll("\\s+", " ");
    }

    private void copyAssetFile(String assetPath, File outFile) throws Exception {
        File parent = outFile.getParentFile();
        if (parent != null && !parent.exists() && !parent.mkdirs()) {
            throw new RuntimeException("Could not create dir: " + parent.getAbsolutePath());
        }

        if (outFile.exists() && !outFile.delete()) {
            throw new RuntimeException("Could not overwrite file: " + outFile.getAbsolutePath());
        }

        try (InputStream in = activity.getAssets().open(assetPath);
             FileOutputStream out = new FileOutputStream(outFile, false)) {
            byte[] buffer = new byte[8192];
            int read;
            while ((read = in.read(buffer)) != -1) {
                out.write(buffer, 0, read);
            }
            out.flush();
        }
    }

    private void copyAssetDir(String assetDir, File outDir) throws Exception {
        String[] children = activity.getAssets().list(assetDir);
        if (children == null) {
            throw new RuntimeException("Asset dir not found: " + assetDir);
        }

        if (children.length == 0) {
            copyAssetFile(assetDir, outDir);
            return;
        }

        if (!outDir.exists() && !outDir.mkdirs()) {
            throw new RuntimeException("Could not create dir: " + outDir.getAbsolutePath());
        }

        for (String child : children) {
            String childAssetPath = assetDir + "/" + child;
            File childOutFile = new File(outDir, child);
            String[] grandChildren = activity.getAssets().list(childAssetPath);

            if (grandChildren != null && grandChildren.length > 0) {
                copyAssetDir(childAssetPath, childOutFile);
            } else {
                copyAssetFile(childAssetPath, childOutFile);
            }
        }
    }

    private void logToUnity(String message) {
        Log.d(TAG, message);
        UnityPlayer.UnitySendMessage(unityReceiverObjectName, "OnSpellLog", message);
    }

    private void errorToUnity(String message) {
        Log.e(TAG, message);
        UnityPlayer.UnitySendMessage(unityReceiverObjectName, "OnSpellError", message);
    }

    private void runOnMainThread(Runnable runnable) {
        new Handler(Looper.getMainLooper()).post(runnable);
    }
}