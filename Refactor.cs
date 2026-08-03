using System;
using System.IO;
using System.Text;

class Refactor
{
    static void Main(string[] args)
    {
        string[] files = new string[] {
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\EasyUnlock.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\FeatureFlagsMods.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\FingerprintWhileDozing.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\KSURootReceiver.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\KeyGuardPinScrambler.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\MultiStatusbarRows.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\NotificationManager.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\ScreenRecord.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\StatusIconTuner.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\ThermalProvider.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\UDFPSManager.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\android\PhoneWindowManager.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\android\ScreenOffKeys.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\android\BrightnessRange.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\android\FaceUpScreenSleep.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\android\HotSpotController.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\android\PackageManager.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\android\ScreenRotation.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\android\StatusbarSize.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\android\SystemScreenRecord.java",
            @"c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\android\TargetOptimizer.java"
        };

        foreach (var file in files)
        {
            if (File.Exists(file))
            {
                System.Diagnostics.Process.Start("git", "checkout -- \"" + file + "\"").WaitForExit();
                ProcessFile(file);
            }
        }
    }

    static void ProcessFile(string filePath)
    {
        string content = File.ReadAllText(filePath);
        string modName = Path.GetFileNameWithoutExtension(filePath);

        content = content.Replace("ReflectedClass.of(", "ReflectedClass.ofIfPossible(");

        int idx = 0;
        StringBuilder sb = new StringBuilder();

        while (idx < content.Length)
        {
            int nextHook = IndexOfAny(content, new string[] { ".before(", ".after(", ".beforeConstruction(", ".afterConstruction(" }, idx);
            if (nextHook == -1)
            {
                sb.Append(content.Substring(idx));
                break;
            }

            int startOfStmt = nextHook;
            while (startOfStmt > 0)
            {
                char c = content[startOfStmt - 1];
                if (c == ';' || c == '}' || c == '{') break;
                startOfStmt--;
            }
            while (startOfStmt < nextHook && char.IsWhiteSpace(content[startOfStmt])) startOfStmt++;

            string beforeHook = content.Substring(startOfStmt, nextHook - startOfStmt).Trim();
            string className = beforeHook;

            if (className.Contains("=") || className.Contains(" ") || className.Length == 0)
            {
                sb.Append(content.Substring(idx, nextHook - idx + 1));
                idx = nextHook + 1;
                continue;
            }

            sb.Append(content.Substring(idx, startOfStmt - idx));
            
            int endOfStmt = FindEndOfStatement(content, nextHook);
            if (endOfStmt == -1)
            {
                sb.Append(content.Substring(startOfStmt));
                break;
            }

            string statement = content.Substring(startOfStmt, endOfStmt - startOfStmt + 1);

            int runIdx = statement.IndexOf(".run(");
            if (runIdx == -1)
            {
                sb.Append(string.Format("try {{ if ({0}.getClazz() != null) {{ {1} }} }} catch (Throwable t) {{ de.robv.android.xposed.XposedBridge.log(\"PixelXpert: [{2}] hook failed: \" + t.getMessage()); }}", className, statement, modName));
            }
            else
            {
                int arrowIdx = statement.IndexOf("->", runIdx);
                if (arrowIdx != -1)
                {
                    int braceIdx = statement.IndexOf("{", arrowIdx);
                    if (braceIdx != -1)
                    {
                        int endBraceIdx = FindMatchingBrace(statement, braceIdx);
                        if (endBraceIdx != -1)
                        {
                            string beforeLambda = statement.Substring(0, braceIdx + 1);
                            string lambdaBody = statement.Substring(braceIdx + 1, endBraceIdx - braceIdx - 1);
                            string afterLambda = statement.Substring(endBraceIdx);

                            string newLambdaBody = string.Format("\n            try {{{0}\n            }} catch (Throwable t) {{ de.robv.android.xposed.XposedBridge.log(\"PixelXpert: [{1}] callback failed: \" + t.getMessage()); }}\n        ", lambdaBody, modName);

                            string newStatement = beforeLambda + newLambdaBody + afterLambda;
                            sb.Append(string.Format("try {{ if ({0}.getClazz() != null) {{\n{1}\n}} }} catch (Throwable t) {{ de.robv.android.xposed.XposedBridge.log(\"PixelXpert: [{2}] hook failed: \" + t.getMessage()); }}", className, newStatement, modName));
                        }
                        else
                        {
                            sb.Append(string.Format("try {{ if ({0}.getClazz() != null) {{ {1} }} }} catch (Throwable t) {{ de.robv.android.xposed.XposedBridge.log(\"PixelXpert: [{2}] hook failed: \" + t.getMessage()); }}", className, statement, modName));
                        }
                    }
                    else
                    {
                        // Handle single-line lambda
                        int lastParen = statement.LastIndexOf(")");
                        if (lastParen != -1)
                        {
                            string beforeLambda = statement.Substring(0, arrowIdx + 2);
                            string lambdaBody = statement.Substring(arrowIdx + 2, lastParen - (arrowIdx + 2)).Trim();
                            // If the body already ends with ';', remove it so we don't get ';;' though ';;' is valid Java
                            if (lambdaBody.EndsWith(";")) lambdaBody = lambdaBody.Substring(0, lambdaBody.Length - 1);

                            string afterLambda = statement.Substring(lastParen);

                            string newLambdaBody = string.Format(" {{ try {{ {0}; }} catch (Throwable t) {{ de.robv.android.xposed.XposedBridge.log(\"PixelXpert: [{1}] callback failed: \" + t.getMessage()); }} }}", lambdaBody, modName);
                            string newStatement = beforeLambda + newLambdaBody + afterLambda;
                            sb.Append(string.Format("try {{ if ({0}.getClazz() != null) {{\n{1}\n}} }} catch (Throwable t) {{ de.robv.android.xposed.XposedBridge.log(\"PixelXpert: [{2}] hook failed: \" + t.getMessage()); }}", className, newStatement, modName));
                        }
                        else
                        {
                            sb.Append(string.Format("try {{ if ({0}.getClazz() != null) {{ {1} }} }} catch (Throwable t) {{ de.robv.android.xposed.XposedBridge.log(\"PixelXpert: [{2}] hook failed: \" + t.getMessage()); }}", className, statement, modName));
                        }
                    }
                }
                else
                {
                    sb.Append(string.Format("try {{ if ({0}.getClazz() != null) {{ {1} }} }} catch (Throwable t) {{ de.robv.android.xposed.XposedBridge.log(\"PixelXpert: [{2}] hook failed: \" + t.getMessage()); }}", className, statement, modName));
                }
            }

            idx = endOfStmt + 1;
        }

        File.WriteAllText(filePath, sb.ToString());
        Console.WriteLine("Processed " + filePath);
    }

    static int IndexOfAny(string str, string[] values, int startIndex)
    {
        int minIdx = -1;
        foreach (var v in values)
        {
            int idx = str.IndexOf(v, startIndex);
            if (idx != -1 && (minIdx == -1 || idx < minIdx))
            {
                minIdx = idx;
            }
        }
        return minIdx;
    }

    static int FindEndOfStatement(string str, int startIndex)
    {
        int braces = 0;
        int parens = 0;
        bool inString = false;
        bool inChar = false;
        bool inLineComment = false;
        bool inBlockComment = false;

        for (int i = startIndex; i < str.Length; i++)
        {
            char c = str[i];
            char nextC = (i + 1 < str.Length) ? str[i + 1] : '\0';

            if (inLineComment)
            {
                if (c == '\n') inLineComment = false;
                continue;
            }
            if (inBlockComment)
            {
                if (c == '*' && nextC == '/')
                {
                    inBlockComment = false;
                    i++;
                }
                continue;
            }

            if (c == '/' && nextC == '/')
            {
                inLineComment = true;
                i++;
                continue;
            }
            if (c == '/' && nextC == '*')
            {
                inBlockComment = true;
                i++;
                continue;
            }

            if (c == '"' && !inChar)
            {
                if (i == 0 || str[i - 1] != '\\') inString = !inString;
            }
            else if (c == '\'' && !inString)
            {
                if (i == 0 || str[i - 1] != '\\') inChar = !inChar;
            }

            if (inString || inChar) continue;

            if (c == '{') braces++;
            else if (c == '}') braces--;
            else if (c == '(') parens++;
            else if (c == ')') parens--;
            else if (c == ';' && braces == 0 && parens == 0)
            {
                return i;
            }
        }
        return -1;
    }

    static int FindMatchingBrace(string str, int startIndex)
    {
        int braces = 0;
        bool inString = false;
        bool inChar = false;
        bool inLineComment = false;
        bool inBlockComment = false;

        for (int i = startIndex; i < str.Length; i++)
        {
            char c = str[i];
            char nextC = (i + 1 < str.Length) ? str[i + 1] : '\0';

            if (inLineComment)
            {
                if (c == '\n') inLineComment = false;
                continue;
            }
            if (inBlockComment)
            {
                if (c == '*' && nextC == '/')
                {
                    inBlockComment = false;
                    i++;
                }
                continue;
            }

            if (c == '/' && nextC == '/')
            {
                inLineComment = true;
                i++;
                continue;
            }
            if (c == '/' && nextC == '*')
            {
                inBlockComment = true;
                i++;
                continue;
            }

            if (c == '"' && !inChar)
            {
                if (i == 0 || str[i - 1] != '\\') inString = !inString;
            }
            else if (c == '\'' && !inString)
            {
                if (i == 0 || str[i - 1] != '\\') inChar = !inChar;
            }

            if (inString || inChar) continue;

            if (c == '{') braces++;
            else if (c == '}')
            {
                braces--;
                if (braces == 0) return i;
            }
        }
        return -1;
    }
}
