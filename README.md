Google Consent Unity Package
===

## Description
This package shows Google's consent form and tells you when ads can be requested.

## Dependencies
- [noname-oneup-singleton](https://github.com/sajadimn/noname-oneup-singleton)
- `com.google.ads.mobile`. Without it the consent step is skipped.

## How to use
```csharp
GoogleConsentManager.Instance.InitializeConsent(() => Debug.Log("Ads can be requested"));
GoogleConsentManager.Instance.ShowPrivacyOptions();
GoogleConsentManager.SetPersonalizedAdsAllowed(false);
GoogleConsentManager.PersonalizedAdsAllowedChanged += allowed => Debug.Log(allowed);
```

Personalized ads (1.1.0): `SetPersonalizedAdsAllowed(false)` keeps the value in `PersonalizedAdsAllowed` (true by default) and sends `PersonalizedAdsAllowedChanged`, so an ads layer can turn personalized ads off, for example for a minor or an unknown age. The consent form still decides when the value is true.

## Changelog
- 1.1.1: web builds skip the consent form, which only exists on Android and iOS.
- 1.1.0: personalized ads value (`PersonalizedAdsAllowed`, `SetPersonalizedAdsAllowed`, `PersonalizedAdsAllowedChanged`).
- 1.0.0: first version.
