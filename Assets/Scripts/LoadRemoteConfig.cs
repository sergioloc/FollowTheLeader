using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.RemoteConfig;


public class LoadRemoteConfig : MonoBehaviour
{
    public struct userAttributes {}
    public struct appAtributes {}

    async void Awake()
    {
        try
        {
            if (UnityServices.State == ServicesInitializationState.Uninitialized)
                await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();

            RemoteConfigService.Instance.FetchCompleted += SetVariables;
            await RemoteConfigService.Instance.FetchConfigsAsync<userAttributes, appAtributes>(
                new userAttributes(),
                new appAtributes());
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private void SetVariables(ConfigResponse response){
        GameValues.jumpForce = RemoteConfigService.Instance.appConfig.GetInt("jumpForce");
        GameValues.speedObserver = RemoteConfigService.Instance.appConfig.GetInt("speedObserver");
        GameValues.speedBaby = RemoteConfigService.Instance.appConfig.GetInt("speedBaby");
        GameValues.speedFull = RemoteConfigService.Instance.appConfig.GetInt("speedFull");
        GameValues.speedAlumni = RemoteConfigService.Instance.appConfig.GetInt("speedAlumni");
    }
}
