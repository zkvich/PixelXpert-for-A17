import re
import sys

def process_file(file_path):
    with open(file_path, 'r', encoding='utf-8') as f:
        content = f.read()

    # Change ReflectedClass.of to ofIfPossible
    content = re.sub(r'ReflectedClass\.of\(\"([^\"]+)\"\)', r'ReflectedClass.ofIfPossible("\1")', content)

    # Make sure XposedBridge is imported
    if 'de.robv.android.xposed.XposedBridge' not in content:
        content = re.sub(r'(import [^;]+;\n)', r'\1import de.robv.android.xposed.XposedBridge;\n', content, count=1)

    with open(file_path, 'w', encoding='utf-8') as f:
        f.write(content)

for p in [
    r'c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\StatusbarMods.java',
    r'c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\KeyguardMods.java',
    r'c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\PowerMenu.java',
    r'c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\QSTileGrid.java',
    r'c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\VolumeTile.java',
    r'c:\Users\zkvich\Documents\PixelXpertA17\app\src\main\java\sh\siava\pixelxpert\xposed\modpacks\systemui\BatteryDataProvider.java'
]:
    process_file(p)
print('Replacement of `of` done.')
