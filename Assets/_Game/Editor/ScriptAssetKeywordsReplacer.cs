using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using System.Linq;
using System.Text.RegularExpressions;
using Sirenix.OdinInspector.Editor;
using Unity.Mathematics;
using Object = UnityEngine.Object;


namespace LoogLib.Editor
{

    public sealed class ScriptAssetKeywordsReplacer : UnityEditor.AssetModificationProcessor
    {
        public static readonly string[] applyFolder =
        {
        "_Game/Scripts",
        };

        public static readonly Dictionary<string, string> replaceKey = new Dictionary<string, string>()
        {
            { "_Game", "SpaceShip" }
        };


        public static readonly string[] notApplyFolder =
        {
        // "LoogLib/Scripts/Common"
    };

        public static bool useScriptFolderInNameSpace = false;
        public static bool changeNamespaceExistsIfDiffirent = true;

        public static int namespaceLevel = 1;

        /// <summary>
        /// Build project path nodes tree for ignoring path in namespace.
        /// Leave 'Children' unset (or empty) to indicate end (leaf) node.
        /// </summary>
        private static readonly PathNode IgnoredPathTree = new PathNode("Assets")
        {
            Children = new PathNode[]
            {
            new PathNode("Scripts")
            {
                Children = new PathNode[]
                {
                    new PathNode("Domain"),
                    new PathNode("Application"),
                    new PathNode("Infrastructure")
                }
            }
            }
        };

        // Hàm xử lý khi menu item được chọn
        [MenuItem("Assets/Correct Namespace", false, 0)]
        static void CorrectNameSpace()
        {
            foreach (Object obj in Selection.objects)
            {
                string path = AssetDatabase.GetAssetPath(obj);
                // Debug.Log($"Selected asset path 1: {path}");
                CheckAndChangeNamespace(path, path);
            }
            // Do something
            // Debug.Log("Custom action called");
        }

        // Kiểm tra xem menu item có được kích hoạt không
        [MenuItem("Assets/Correct Namespace", true)]
        static bool ValidateCorrectNameSpace()
        {
            // Chỉ kích hoạt nếu file asset được chọn là file cs
            return Selection.activeObject != null && Selection.activeObject.GetType() == typeof(MonoScript);
        }
        /// <summary>
        ///  This gets called for every .meta file created by the Editor.
        /// </summary>
        public static void OnWillCreateAsset(string path)
        {
            CheckAndChangeNamespace(path, path);
        }

        static AssetMoveResult OnWillMoveAsset(string sourcePath, string destinationPath)
        {
            // Debug.Log($"Asset {sourcePath} is about to be moved to {destinationPath}");
            CheckAndChangeNamespace(sourcePath, destinationPath);

            return AssetMoveResult.DidNotMove;
        }
        static string[] OnWillSaveAssets(string[] paths)
        {
            // Debug.Log("OnWillSaveAssets");
            // foreach (string path in paths)
            //     Debug.Log(path);
            return paths;
        }


        private static void CheckAndChangeNamespace(string currentAssetPath, string finalAssetPath)
        {
            currentAssetPath = currentAssetPath.Replace(".meta", string.Empty);

            if (!currentAssetPath.EndsWith(".cs")
                // || applyFolder.FirstOrDefault(x => path.Contains(x)) == null
                || applyFolder.FirstOrDefault(x => finalAssetPath.Contains(x)) == null
                // || notApplyFolder.FirstOrDefault(x => path.Contains(x)) != null
                || notApplyFolder.FirstOrDefault(x => finalAssetPath.Contains(x)) != null
               )
            {
                return;
            }

            var systemProjectPath = Application.dataPath.Substring(0, Application.dataPath.LastIndexOf("Assets"));
            var currentSystemPath = currentAssetPath.Insert(0, systemProjectPath);
            var finalSystemPath = finalAssetPath.Insert(0, systemProjectPath);
            // if (applyFolder.FirstOrDefault(x => path.Contains(x)) == null)
            // {
            //     CheckRemoveTemplateNameSpace(systemPath, path);
            //     return;
            // }


            ReplaceScriptKeywords(currentSystemPath, finalSystemPath, currentAssetPath, finalAssetPath);


            AssetDatabase.Refresh();
        }

        private static void CheckRemoveTemplateNameSpace(string systemPath, string projectPath)
        {
            var fileData = File.ReadAllText(systemPath);
            if (fileData.IndexOf("#NAMESPACE#") <= -1)
            {
                return;
            }

            // fileData = fileData.Replace("#NAMESPACE#", fullNamespace);
            File.WriteAllText(systemPath, fileData);
        }

        private static string AddPathSign(string pathString)
        {
            return pathString.EndsWith("/") ? pathString : pathString + "/";
        }

        private static string BuildNamespace(string systemPath)
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(EditorSettings.projectGenerationRootNamespace))
            {
                parts.Add(EditorSettings.projectGenerationRootNamespace);
            }

            if (!string.IsNullOrWhiteSpace(systemPath))
            {
                parts.Add(systemPath);
            }

            var fullNamespace = string.Join(".", parts);

            return string.IsNullOrWhiteSpace(fullNamespace)
                ? "RootNamespaceNotSet"
                : fullNamespace;
        }

        private static void ReplaceScriptKeywords(string currentSystemPath, string finalSystemPath, string currentAssetPath,
            string finalAssetPath)
        {
            var finalDirectoryPath = finalAssetPath.Substring(0, finalAssetPath.LastIndexOf('/'));  //only path directory
            finalDirectoryPath = TrimPathMembers(finalDirectoryPath, IgnoredPathTree).Replace('/', '.').Trim('.');  //strip empty, change slash(/) to dot(.)
                                                                                                                    // projectPath = projectPath.Replace(".Scripts.", ".").Replace(".Script.", ".");
            var subPath = finalDirectoryPath.Split('.').ToList();       //memory array directory
            var fullNamespace = BuildNamespace(finalDirectoryPath);
            fullNamespace = string.Join(".", finalDirectoryPath.Split('.').Where(x =>
                useScriptFolderInNameSpace ||
                (
                    x.ToLower() != "script"
                    && x.ToLower() != "scripts"
                )
            ).Take(1 + namespaceLevel))
            .Replace(' ', '_');
            foreach (var replace in replaceKey)
            {
                fullNamespace = fullNamespace.Replace(replace.Key, replace.Value);
            }

            // if (projectPath.IndexOf(".Script") > 0)
            // {
            //     projectPath = projectPath.Substring(0, projectPath.IndexOf(".Script"));
            // }

            if (!File.Exists(currentSystemPath))
            {
                Debug.LogWarning($"File Not found cant add namespace {currentSystemPath}");
                return;
            }
            var fileData = File.ReadAllText(currentSystemPath);
            if (fileData.IndexOf("#NAMESPACE#") > -1)
            {
                //create new with template unity already custom
                fileData = fileData.Replace("#NAMESPACE#", fullNamespace);
            }
            else if (fileData.IndexOf("namespace") > -1)
            {
                //exists name space in file
                if (changeNamespaceExistsIfDiffirent)
                {
                    DetectDiffirentNameSpace(fileData, currentSystemPath, fullNamespace);
                }
                return;
            }
            else
            {
                // Find the last "using" statement in the file
                var m = Regex.Match(fileData, @"using[^;]*;", RegexOptions.RightToLeft);

                // Insert a new namespace declaration after the last "using" statement
                fileData = fileData.Substring(0, m.Index + m.Length) +      //data start of file to last using statement(include)
                           Regex.Replace(fileData.Substring(m.Index + m.Length), "(\r\n|\r|\n)", "\r\n\t"); //all new lines in the file will be added a tab for readability
                fileData = fileData.Insert(m.Index + m.Length, $"\r\n\r\nnamespace {fullNamespace}\r\n{{");  //add name space

                // Add a closing brace to the end of the file to close the namespace block
                fileData = fileData + "\r\n}";

            }

            File.WriteAllText(currentSystemPath, fileData);
        }

        private static void DetectDiffirentNameSpace(string fileData, string currentSystemPath, string fullNamespace)
        {
            string pattern = @"namespace[^{]+{";

            Match match = Regex.Match(fileData, pattern);
            if (match.Success)
            {
                string namespaceDeclaration = match.Value.Replace("namespace", "").Replace("{", "");
                namespaceDeclaration = Regex.Replace(namespaceDeclaration, @"\s+", "");
                if (namespaceDeclaration != fullNamespace)
                {
                    namespaceDeclaration = match.Value.Replace(namespaceDeclaration, fullNamespace);
                    fileData = fileData.Replace(match.Value, namespaceDeclaration);
                    File.WriteAllText(currentSystemPath, fileData);
                }
            }

        }

        private static string TrimPathMembers(string projectPath, PathNode pathNode)
        {
            if (pathNode == null || !pathNode.Matches(projectPath))
            {
                return projectPath;
            }

            var trimString = projectPath.Length > pathNode.Name.Length
                ? AddPathSign(pathNode.Name)
                : pathNode.Name;

            projectPath = projectPath.Remove(0, trimString.Length);

            if (!pathNode.IsLeaf)
            {
                foreach (var childNode in pathNode.Children)
                {
                    projectPath = TrimPathMembers(projectPath, childNode);
                }
            }

            return projectPath;
        }


        private sealed class PathNode
        {
            public string Name { get; } = string.Empty;
            public PathNode[] Children { get; set; } = new PathNode[0];

            public bool IsLeaf => Children == null || Children.Length == 0;


            public PathNode(string name)
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ArgumentNullException(nameof(name));
                }

                // Forcing name to NOT end with '/'
                this.Name = name.EndsWith("/")
                    ? name.Substring(name.Length - 2, 1)
                    : name;
            }


            public bool Matches(string path)
            {
                return !string.IsNullOrWhiteSpace(Name) &&
                       path.StartsWith(Name, StringComparison.InvariantCultureIgnoreCase);
            }
        }
    }
}