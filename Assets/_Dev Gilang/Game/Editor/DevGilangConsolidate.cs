#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

// Menu: Tools > Dev Gilang
//  - Preview Move Used Assets : TIDAK memindahkan apa pun, hanya menulis Game/Move_Preview.md
//  - Move Used Assets Here    : memindahkan semua aset non-script yang dipakai scene ke Game/Assets/<jenis>/
// Pakai AssetDatabase.MoveAsset, jadi GUID tetap dan referensi di scene tidak putus.
public static class DevGilangConsolidate
{
    const string Root = "Assets/_Dev Gilang/Game";
    const string ScenePath = Root + "/Scenes/KoalaDungeon 1.unity";
    const string Dest = Root + "/Assets";

    // folder yang tidak boleh dipindah (dimuat lewat path / bagian engine)
    static readonly string[] SkipFolders =
        { "/Resources/", "/Editor/", "/Plugins/", "/StreamingAssets/", "/Gizmos/", "TextMesh Pro/", "/Editor Default Resources/" };

    static List<string> GetCandidates(List<string> skipped)
    {
        var roots = new List<string> { ScenePath };
        roots.AddRange(AssetDatabase.FindAssets("t:Prefab", new[] { Root + "/Prefabs" }).Select(AssetDatabase.GUIDToAssetPath));
        var result = new List<string>();
        foreach (var p in AssetDatabase.GetDependencies(roots.ToArray(), true).Distinct().OrderBy(x => x))
        {
            if (!p.StartsWith("Assets/")) continue;                       // Packages/ tidak disentuh
            if (p.StartsWith("Assets/_Dev Gilang/")) continue;            // sudah di folder kita
            string ext = Path.GetExtension(p).ToLower();
            if (ext == ".cs" || ext == ".dll" || ext == ".unity" || ext == ".asmdef") continue;
            if (SkipFolders.Any(s => p.Contains(s))) { skipped.Add(p); continue; }
            result.Add(p);
        }
        return result;
    }

    static string Category(string p)
    {
        string ext = Path.GetExtension(p).ToLower();
        switch (ext)
        {
            case ".prefab": return "Prefabs";
            case ".png": case ".jpg": case ".jpeg": case ".tga": case ".psd": case ".gif": return "Sprites";
            case ".mat": return "Materials";
            case ".anim": case ".controller": case ".overridecontroller": return "Animation";
            case ".wav": case ".mp3": case ".ogg": case ".mixer": return "Audio";
            case ".ttf": case ".otf": return "Fonts";
            case ".shader": case ".shadergraph": case ".cginc": case ".hlsl": return "Shaders";
        }
        if (ext == ".asset")
        {
            var a = AssetDatabase.LoadMainAssetAtPath(p);
            if (a is TileBase) return "Tiles";
            if (a != null && a.GetType().Name == "TMP_FontAsset") return "Fonts";
            return "Data";
        }
        return "Other";
    }

    static string Target(string src)
    {
        string t = Dest + "/" + Category(src) + "/" + Path.GetFileName(src);
        return t;
    }

    [MenuItem("Tools/Dev Gilang/Preview Move Used Assets")]
    static void Preview()
    {
        var skipped = new List<string>();
        var list = GetCandidates(skipped);
        var sb = new StringBuilder();
        sb.AppendLine("# Move Preview (belum ada yang dipindah)");
        sb.AppendLine();
        sb.AppendLine("Akan dipindah: " + list.Count + " aset. Dilewati: " + skipped.Count + ".");
        sb.AppendLine();
        foreach (var g in list.GroupBy(Category))
        {
            sb.AppendLine("## " + g.Key + " (" + g.Count() + ")");
            foreach (var p in g) sb.AppendLine("- " + p);
            sb.AppendLine();
        }
        sb.AppendLine("## Dilewati (Resources/Editor/Plugins/TextMesh Pro dll)");
        foreach (var p in skipped) sb.AppendLine("- " + p);
        File.WriteAllText(Path.Combine(Application.dataPath, "_Dev Gilang/Game/Move_Preview.md"), sb.ToString());
        AssetDatabase.Refresh();
        Debug.Log("Preview selesai: " + list.Count + " aset akan dipindah. Lihat Game/Move_Preview.md");
    }

    [MenuItem("Tools/Dev Gilang/Move Used Assets Here")]
    static void MoveAll()
    {
        var skipped = new List<string>();
        var list = GetCandidates(skipped);
        if (!EditorUtility.DisplayDialog("Pindahkan aset",
            list.Count + " aset akan dipindah ke " + Dest + ".\nPastikan project sudah dibackup. Lanjut?", "Pindahkan", "Batal"))
            return;

        var log = new StringBuilder();
        int ok = 0, fail = 0;
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var src in list)
            {
                string dst = Target(src);
                Directory.CreateDirectory(Path.Combine(Application.dataPath, "..", Path.GetDirectoryName(dst)));
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        AssetDatabase.Refresh();

        foreach (var src in list)
        {
            string dst = AssetDatabase.GenerateUniqueAssetPath(Target(src));
            string err = AssetDatabase.MoveAsset(src, dst);
            if (string.IsNullOrEmpty(err)) { ok++; log.AppendLine("OK   " + src + " -> " + dst); }
            else { fail++; log.AppendLine("FAIL " + src + " : " + err); }
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        File.WriteAllText(Path.Combine(Application.dataPath, "_Dev Gilang/Game/Move_Log.txt"), log.ToString());
        AssetDatabase.Refresh();
        Debug.Log("Pindah selesai. Berhasil: " + ok + ", gagal: " + fail + ". Lihat Game/Move_Log.txt");
    }
}
#endif
