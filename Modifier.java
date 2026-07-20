import java.io.File;
import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

public class Modifier {
    public static void main(String[] args) throws Exception {
        String[] files = {
            "StatusbarMods.java",
            "KeyguardMods.java",
            "PowerMenu.java",
            "QSTileGrid.java",
            "VolumeTile.java",
            "BatteryDataProvider.java"
        };
        String dir = "C:\\Users\\zkvich\\Documents\\PixelXpertA17\\app\\src\\main\\java\\sh\\siava\\pixelxpert\\xposed\\modpacks\\systemui\\";
        for (String f : files) {
            processFile(Paths.get(dir + f));
        }
    }

    static void processFile(Path path) throws Exception {
        String content = new String(Files.readAllBytes(path));

        // Ensure XposedBridge import
        if (!content.contains("import de.robv.android.xposed.XposedBridge;")) {
            content = content.replaceFirst("(import .+;\\r?\\n)", "$1import de.robv.android.xposed.XposedBridge;\n");
        }

        // Change ReflectedClass.of("...") to ofIfPossible("...")
        content = content.replaceAll("ReflectedClass\\.of\\(\"([^\"]+)\"\\)", "ReflectedClass.ofIfPossible(\"$1\")");

        Files.write(path, content.getBytes());
    }
}
