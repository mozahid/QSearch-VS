using System;
using System.Globalization;
using System.Runtime.InteropServices;


#if ANDROID
    using Android.Content;
    using Android.Views.InputMethods;
#endif
#if IOS
    using UIKit;
#endif

namespace QSearch;

public class LangDetection
{
    private string languageDetected = "en";
#if WINDOWS
    [DllImport("user32.dll")]
    private static extern IntPtr GetKeyboardLayout(uint threadId);

#endif
    public LangDetection()
    {
#if ANDROID
    var imm = Android.App.Application.Context.GetSystemService(Context.InputMethodService) as InputMethodManager;
    if (imm != null)
    {
        // Get the current subtype (keyboard layout/language)
        var subtype = imm.CurrentInputMethodSubtype;
        if (subtype != null)
        {
#if ANDROID24_0_OR_GREATER
                var langTag = subtype.LanguageTag;
#else
                var langTag = subtype.Locale;    
#endif
                languageDetected = langTag.Substring(0, 2);
        }
    }
#endif
#if IOS
#pragma warning disable CA1422
    languageDetected = UITextInputMode.CurrentInputMode?.PrimaryLanguage.Substring(0, 2) ?? "en";
#pragma warning restore CA1422
#endif
#if WINDOWS
        languageDetected = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
#endif
    }


    public LangDetection(string input)
    {
#if !WINDOWS
        if (input.Any(c => c >= 0x0600 && c <= 0x06FF))
        {
            languageDetected = "ar";
             string urduPattern = @"[\u067E\u0686\u0698\u06A9\u06AF\u0679\u0688\u0691\u06D2\u06BA]";
            Regex urduRegex = new Regex(urduPattern);
            if (urduRegex.IsMatch(input))
            {                
                languageDetected = "ur";
            }
        }
        else 
        {
            Regex regex = new Regex(@"[A-Za-z]+");   
            if (regex.IsMatch(input))
            {
                languageDetected = "en";
            }
            else
            {
                languageDetected = "fr";
            }
        }
#else
        var culture = GetActiveCulture();
        languageDetected = culture.TwoLetterISOLanguageName; // e.g. "en" or "ar"
#endif 
    }
    public string LanguageDetected
    {
        get { return languageDetected; }
    }
    public CultureInfo GetActiveCulture()
    {
        // threadId 0 means the current thread.
        IntPtr layout = GetKeyboardLayout(0);
        int languageId = (int)(layout.ToInt64() & 0xFFFF);

        return CultureInfo.GetCultureInfo(languageId);
    }

}
