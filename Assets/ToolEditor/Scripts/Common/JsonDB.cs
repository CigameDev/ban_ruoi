using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace Game02ToolEditor
{
    public class JsonDB : IDataManager
    {

        
        public string file;

        public JsonDB(string fname)
        {
            file = fname;
        }

        public void Save<T>(T data)
        {
            string json = JsonUtility.ToJson(data);
            File.WriteAllText(file, json);
            //WriteToFile(file, json);
        }

        public T Load<T>(T model)
        {
            model = (T)Activator.CreateInstance(typeof(T), new object[] { });
            //string json = ReadFromFile(file);
#if UNITY_EDITOR
            AssetDatabase.Refresh();
#endif
            var filePath = file.Replace(".json", "");
            TextAsset jsonFile = Resources.Load<TextAsset>(filePath);
            Debug.Log(jsonFile);
            JsonUtility.FromJsonOverwrite(jsonFile.text, model);
            return model;
        }

        private void WriteToFile(string fileName, string json)
        {
            string path = GetFilePath(fileName);
            FileStream fileStream = new FileStream(path, FileMode.Create);

            using (StreamWriter writer = new StreamWriter(fileStream))
            {
                writer.Write(json);
            }
        }

        private string ReadFromFile(string fileName)
        {

            string path = GetFilePath(fileName);
            if (File.Exists(path))
            {
                using (StreamReader reader = new StreamReader(path))
                {
                    string json = reader.ReadToEnd();
                    return json;
                }
            }
            else
            {
                Debug.LogWarning("File not found");
            }
            return "Success";
        }

        private string GetFilePath(string fileName)
        {
            //return Application.persistentDataPath + "/" + fileName;
            return Application.dataPath + "/Resources/" + fileName;
        }
    }
}