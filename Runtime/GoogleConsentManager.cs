#if ONEUP_ADMOB && (!UNITY_WEBGL || UNITY_EDITOR)
using System;
using UnityEngine;
using GoogleMobileAds.Ump.Api;

public class GoogleConsentManager : MonoSingleton<GoogleConsentManager>
{
    private bool consentState;
    private Action onCanRequestAds;

    public static bool PersonalizedAdsAllowed { get; private set; } = true;
    public static event Action<bool> PersonalizedAdsAllowedChanged;

    public static void SetPersonalizedAdsAllowed(bool allowed)
    {
        PersonalizedAdsAllowed = allowed;
        PersonalizedAdsAllowedChanged?.Invoke(allowed);
    }

    public void InitializeConsent(Action onCanRequestAds)
    {
        this.onCanRequestAds = onCanRequestAds;
        ConsentRequestParameters requestParameters = new ConsentRequestParameters();
        ConsentInformation.Update(requestParameters, OnConsentInfoUpdated);
    }

    private void OnConsentInfoUpdated(FormError error)
    {
        if (error != null)
        {
            Debug.LogError("GoogleConsentManager - UMP Update Error: " + error.Message);
            OnDoneConsent();
            return;
        }

        Debug.Log("GoogleConsentManager - UMP Consent Status: " + ConsentInformation.ConsentStatus);
        ConsentForm.LoadAndShowConsentFormIfRequired(OnConsentFormDismissed);
    }

    private void OnConsentFormDismissed(FormError error)
    {
        if (error != null)
        {
            Debug.LogError("GoogleConsentManager - UMP Consent Form Error: " + error.Message);
        }

        OnDoneConsent();
    }

    private void OnDoneConsent()
    {
        if (consentState)
            return;

        if (!ConsentInformation.CanRequestAds())
        {
            Debug.Log("GoogleConsentManager - UMP: Ads cannot be requested.");
            return;
        }

        consentState = true;
        Debug.Log("GoogleConsentManager - UMP: Ads can be requested.");
        onCanRequestAds?.Invoke();
    }

    public void ShowPrivacyOptions()
    {
        if (ConsentInformation.PrivacyOptionsRequirementStatus != PrivacyOptionsRequirementStatus.Required)
        {
            Debug.Log("GoogleConsentManager - UMP: Privacy options are not required.");
            return;
        }

        ConsentForm.ShowPrivacyOptionsForm((FormError error) =>
            {
                if (error != null)
                {
                    Debug.LogError("GoogleConsentManager - Privacy Options Error: " + error.Message);
                }
            }
        );
    }
}
#else
using System;
using UnityEngine;

public class GoogleConsentManager : MonoSingleton<GoogleConsentManager>
{
    public static bool PersonalizedAdsAllowed { get; private set; } = true;
    public static event Action<bool> PersonalizedAdsAllowedChanged;

    public static void SetPersonalizedAdsAllowed(bool allowed)
    {
        PersonalizedAdsAllowed = allowed;
        PersonalizedAdsAllowedChanged?.Invoke(allowed);
    }

    public void InitializeConsent(Action onCanRequestAds)
    {
        Debug.LogWarning("GoogleConsentManager - Google Mobile Ads is not available here, skipping consent.");
        onCanRequestAds?.Invoke();
    }

    public void ShowPrivacyOptions()
    {
    }
}
#endif
