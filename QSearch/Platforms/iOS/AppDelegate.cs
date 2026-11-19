using Foundation;
using SQLitePCL;

namespace QSearch;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
    protected override  MauiApp CreateMauiApp()
    {
        /// use if working without SQLCipher encryption
         SQLitePCL.raw.SetProvider(new SQLite3Provider_sqlite3());
        // #if IOS
        // // Forces .NET 10 native AOT compilation to map to the internal SQLCipher provider
        // // instead of the default open-source or native iOS system sqlite provider.
        //     SQLitePCL.raw.SetProvider(new SQLitePCL.SQLite3Provider_internal());
        // #else
        //     SQLitePCL.raw.SetProvider(new SQLitePCL.SQLite3Provider_sqlcipher());
        // #endif
        // SQLitePCL.Batteries_V2.Init();    
        return MauiProgram.CreateMauiApp();
    }
}

