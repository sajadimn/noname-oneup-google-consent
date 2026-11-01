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
```
