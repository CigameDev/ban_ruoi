using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json.Serialization;
using System.Reflection;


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
            JsonSerializerSettings settings = new JsonSerializerSettings();
            settings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            settings.NullValueHandling = NullValueHandling.Ignore;
            settings.ContractResolver = new CustomContractResolver();
            string jsonData = JsonConvert.SerializeObject(data, Formatting.Indented, settings);
            Debug.Log(jsonData);
            //File.WriteAllText(file, jsonData);
            WriteToFile(file, jsonData);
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

    public class CustomContractResolver : DefaultContractResolver
    {
        protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
        {
            JsonProperty property = base.CreateProperty(member, memberSerialization);

            if (property.PropertyType == typeof(Sprite))
            {
                property.ShouldSerialize = _ => false;
            }

            if (property.PropertyType == typeof(GameObject))
            {
                property.ShouldSerialize = _ => false;
            }

            return property;
        }
    }
}