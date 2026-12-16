#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Menu: Tools > Dev Gilang
// 1) Export Dependency Report  -> menulis Game/Dependency_Report.md (daftar semua aset yang dipakai scene)
// 2) Copy Evidence Assets      -> menyalin salinan aset (bukan script) ke Game/Evidence/ untuk bukti presentasi
public static class DevGilangEvidence
{
    const string Root = "Assets/_Dev Gilang/Game";
    const string ScenePath = Root + "/Scenes/KoalaDungeon 1.unity";

    static List<string> GetDeps()
    {
        var roots = new List<string> { ScenePath };
        roots.AddRange(AssetDatabase.FindAssets("t:Prefab", new[] { Root + "/Prefabs" })
            .Select(AssetDatabase.GUIDToAssetPath));
        return AssetDatabase.GetDependencies(roots.ToArray(), true)
            .Where(p => !p.StartsWith("Packages/") && !p.EndsWith(".cs") && !p.EndsWith(".dll"))
            .Distinct().OrderBy(p => p).ToList();
    }

    [MenuItem("Tools/Dev Gilang/Export Dependency Report")]
    static void Report()
    {
        var deps = GetDeps();
        var sb = new StringBuilder();
        sb.AppendLine("# Dependency Report - KoalaDungeon 1");
        sb.AppendLine();
        sb.AppendLine("Total aset non-script yang dipakai: " + deps.Count);
        sb.AppendLine();
        foreach (var g in deps.GroupBy(p => string.Join("/", p.Split('/').Take(3))))
        {
            sb.AppendLine("## " + g.Key + " (" + g.Count() + ")");
            foreach (var p in g) sb.AppendLine("- " + p);
            sb.AppendLine();
        }
        File.WriteAllText(Path.Combine(Application.dataPath, "_Dev Gilang/Game/Dependency_Report.md"), sb.ToString());
        AssetDatabase.Refresh();
        Debug.Log("Dependency report selesai: " + deps.Count + " aset.");
    }

    [MenuItem("Tools/Dev Gilang/Copy Evidence Assets")]
    static void CopyEvidence()
    {
        var deps = GetDeps().Where(p => p.StartsWith("Assets/") && !p.StartsWith("Assets/_Dev Gilang/")).ToList();
        int n = 0;
        foreach (var src in deps)
        {
            string dst = Root + "/Evidence/" + src.Substring("Assets/".Length);
            string dir = Path.GetDirectoryName(dst).Replace('\\', '/');
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "..", dir));
            if (AssetDatabase.LoadMainAssetAtPath(dst) != null) continue;
            AssetDatabase.Refresh();
            if (AssetDatabase.CopyAsset(src, dst)) n++;
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Evidence: " + n + " aset disalin ke " + Root + "/Evidence");
    }
}
#endif
