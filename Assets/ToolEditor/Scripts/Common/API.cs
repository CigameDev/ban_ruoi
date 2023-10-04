using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public static class API
{
    public const string AccessToken = "";
    public const string APIToken = "";
    public const string APIEndPoint = "https://getpantry.cloud/apiv1/pantry/7ac10dfd-82e6-42bb-a843-197c3650f5a6/basket/";

    public static void ReplaceBasket(string json, string endpoint, Action OnSuccess, Action<int, string> OnError)
    {
        Debug.Log($"UpdateBasket: json");
        if (string.IsNullOrEmpty(json)) return;
        var webRq = CreateWebRequestWithData($"{endpoint}", json, HTTPMethods.Post);
        WebHelper.StartCoroutine(SendWebRequest(webRq, OnSuccess, OnError));
    }

    public static void UpdateBasket(string json, string endpoint, Action OnSuccess, Action<int, string> OnError)
    {
        Debug.Log($"UpdateBasket: json");
        if (string.IsNullOrEmpty(json)) return;
        var webRq = CreateWebRequestWithData($"{endpoint}", json, HTTPMethods.Put);
        WebHelper.StartCoroutine(SendWebRequest(webRq, OnSuccess, OnError));
    }

    public static void GetBasket( string endpoint, Action<string> OnSuccess, Action<int, string> OnError)
    {
        Debug.Log($"GetBasket:");
        var webRq = CreateWebRequest($"{endpoint}", HTTPMethods.Get);
        WebHelper.StartCoroutine(SendWebRequest(webRq, OnSuccess, OnError));
    }

    private static MonoBehaviour WebHelper
    {
        get
        {
            return GameServiceManager.Instance;
        }
    }
    #region Common
    private static IEnumerator SendWebRequest(UnityWebRequest request, Action<string> OnSuccess, Action<int, string> OnError)
    {
        yield return request.SendWebRequest();

        OnRequestFinished(request, OnSuccess, OnError);
    }

    private static IEnumerator SendWebRequest(UnityWebRequest request, Action OnSuccess, Action<int, string> OnError)
    {
        yield return request.SendWebRequest();

        OnRequestFinished(request, OnSuccess, OnError);
    }

    private static string Sanitize<T>(T data)
    {
        return data.ToString();
    }

    private static void OnRequestFinished(UnityWebRequest request, Action<string> OnSucces, Action<int, string> OnError)
    {
        switch (request.result)
        {
            // The request finished without any problem.
            case UnityWebRequest.Result.Success:
                Debug.Log(request.downloadHandler.text);
                if (string.IsNullOrEmpty(request.error))
                {
                    string strData = request.downloadHandler.text;
                    // Everything went as expected!
                    try
                    {
                        //var result = JsonConvert.DeserializeObject<T>(strData);
                        var result = strData;
                        OnSucces?.Invoke(result);
                    }
                    catch (JsonException)
                    {
                        Debug.Log(request.downloadHandler.text);
                        Debug.Log(request.url + " \nSerializable Error !");
                        OnError?.Invoke(1, "Serializable Error !");
                    }
                }
                else
                {
                    Debug.LogError(request.url + " \n" + request.responseCode + " " + request.error);
                    OnError?.Invoke((int)request.responseCode, request.error);
                }
                break;

            default:
                Debug.LogError(request.url + " \n" + request.responseCode + " \n" + request.error + " \n" + request.downloadHandler.text);
                string error = request.downloadHandler.text;
                ErrorMessage errorContent = null;

                try
                {
                    errorContent = JsonConvert.DeserializeObject<ErrorMessage>(error);
                }
                catch (Exception) { }

                if (errorContent != null)
                    error = errorContent.errorMessage;
                else
                    error = request.error;

                OnError?.Invoke((int)request.responseCode, error);
                break;
        }
        request.Dispose();
    }

    private static void OnRequestFinished(UnityWebRequest request, Action OnSucces, Action<int, string> OnError)
    {
        switch (request.result)
        {
            // The request finished without any problem.
            case UnityWebRequest.Result.Success:
                Debug.Log(request.downloadHandler.text);
                if (string.IsNullOrEmpty(request.error))
                {
                    OnSucces?.Invoke();
                }
                else
                {
                    Debug.LogError(request.url + " \n" + request.responseCode + " " + request.error);
                    OnError?.Invoke((int)request.responseCode, request.error);
                }
                break;

            default:
                Debug.LogError(request.url + " \n" + request.responseCode + " \n" + request.error + " \n" + request.downloadHandler.text);
                string error = request.downloadHandler.text;
                ErrorMessage errorContent = null;

                try
                {
                    errorContent = JsonConvert.DeserializeObject<ErrorMessage>(error);
                }
                catch (Exception) { }

                if (errorContent != null)
                    error = errorContent.errorMessage;
                else
                    error = request.error;

                OnError?.Invoke((int)request.responseCode, error);
                break;
        }
    }

    private static UnityWebRequest CreateWebRequest(string endPoint, HTTPMethods methodType)
    {
        var request = new UnityWebRequest($"{APIEndPoint}{endPoint}", methodType.ToString());
        request.downloadHandler = new DownloadHandlerBuffer();
        if (!string.IsNullOrEmpty(AccessToken))
            request.SetRequestHeader("Authorization", $"Bearer {AccessToken}");
        if (!string.IsNullOrEmpty(APIToken))
        {
            request.SetRequestHeader("token", APIToken);
        }
        return request;
    }

    private static UnityWebRequest CreateWebRequestWithData(string endPoint, string json, HTTPMethods methodType)
    {
        var request = CreateWebRequest(endPoint, methodType);
        request.SetRequestHeader("Content-Type", "application/json; charset=UTF-8");
        request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        return request;
    }

    #endregion
}

public class ErrorMessage
{
    public string error;
    public string errorCode;
    public string errorMessage;
}

public enum HTTPMethods : byte
{
    Get,
    Head,
    Post,
    Put,
    Delete,
    Patch,
    Merge,
    Options,
    Connect
}