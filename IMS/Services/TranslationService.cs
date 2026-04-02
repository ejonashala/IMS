using IMS.Services.Interfaces;
using Microsoft.AspNetCore.Http;

public class TranslationService : ITranslationService
{
    private readonly IHttpContextAccessor _http;

    public TranslationService(IHttpContextAccessor http)
    {
        _http = http;
    }

    public string T(string key)
    {
        var lang = _http.HttpContext?.Session.GetString("Language") ?? "sq";

        return lang switch
        {
            "en" => En.ContainsKey(key) ? En[key] : key,
            _ => Sq.ContainsKey(key) ? Sq[key] : key
        };
    }

    private static readonly Dictionary<string, string> Sq = new()
    {
        //sidebari
        ["dashboard"] = "Paneli",
        ["products"] = "Produktet",
        ["categories"] = "Kategoritë",
        ["users"] = "Përdoruesit",
        ["reports"] = "Raportet",
        ["settings"] = "Cilësimet",
        ["logout"] = "Dil",

        //Dashboard
        ["dashboard_summary"] = "Përmbledhje e shpejtë e sistemit IMS.",
        ["total_products"] = "Produkte gjithsej",
        ["active_users"] = "Përdorues aktiv",
        ["low_stock"] = "Produkte me stok të ulët",
        ["recent_products"] = "Produktet e fundit",
        ["products_last_24h"] = "Produkte të shtuara 24 orët e fundit",
        ["statistics"] = "Statistika",

        // Products
        ["Produktet"] = "Produktet",
        ["Shto Produkt"] = "Shto Produkt",
        ["Search"] = "Kërko",
        ["Image"] = "Foto",
        ["Emri"] = "Emri",
        ["Kategoria"] = "Kategoria",
        ["Çmimi"] = "Çmimi",
        ["Stoku"] = "Stoku",
        ["Veprimet"] = "Veprimet",
        ["Edit"] = "Modifiko",
        ["Delete"] = "Fshi",
        ["Emri i produktit"] = "Emri i produktit",
        ["Sasia në stok"] = "Sasia në stok",
        ["Foto e produktit"] = "Foto e produktit",
        ["Zgjidh Foto"] = "Zgjidh Foto",
        ["Anulo"] = "Anulo",
        ["Ruaj Ndryshimet"] = "Ruaj Ndryshimet",
        ["A je i sigurt që dëshiron ta fshish këtë produkt?"] = "A je i sigurt që dëshiron ta fshish këtë produkt?",
        ["Fshi Produktin"] = "Fshi Produktin",
        ["Zgjidh kategorinë"] = "Zgjidh kategorinë",
        ["Përshkrimi"] = "Përshkrimi",
        ["Ruaj Produktin"] = "Ruaj Produktin",

        // Users
        ["Përdoruesit"] = "Përdoruesit",
        ["Veprim i rrezikshëm"] = "Veprim i rrezikshëm",
        ["Ruaj"] = "Ruaj",
        ["A  je i sigurt që dëshiron ta fshish këtë user"] = "A  je i sigurt që dëshiron ta fshish këtë përdorues",
        ["Kujdes"] = "Kujdes",
        ["Kjo është llogarija me të cilën je aktualisht i loguar."] = "Kjo është llogarija me të cilën je aktualisht i loguar.",
        ["Pas fshirjes do të bëhet"] = "Pas fshirjes do të bëhet",
        ["logout automatik"] = "logout automatik",
        ["dhe kjo llogari nuk do të ekzistojë më."] = "dhe kjo llogari nuk do të ekzistojë më.",
        ["Fshi"] = "Fshi",

        // Category
        ["Kategoritë"] = "Kategoritë",
        ["Shto Kategori"] = "Shto Kategori",
        ["Produkte"] = "Produkte",
        ["Veprimi nuk u krye"] = "Veprimi nuk u krye",
        ["Emri i kategorisë"] = "Emri i kategorisë",
        ["A je i sigurt që dëshiron ta fshish këtë kategori"] = "A je i sigurt që dëshiron ta fshish këtë kategori",

        //Reports
        ["Reports"] = "Raportet",
        ["Produktet me stok të ulët"] = "Produktet me stok të ulët",
        ["Produkt"] = "Produkt",
        ["Kategori"] = "Kategori",
        ["Stok"] = "Stok",
        ["Nuk ka produkte me stok të ulët"] = "Nuk ka produkte me stok të ulët",
        ["Numri i produkteve për kategori"] = "Numri i produkteve për kategori",
        ["Kategoria"] = "Kategoria",
        ["Numri i produkteve"] = "Numri i produkteve",

        // Settings
        ["Cilësimet"] = "Cilësimet",
        ["Llogaria"] = "Llogaria",
        ["Preferencat"] = "Preferencat",
        ["Fjalëkalimi"] = "Fjalëkalimi",
        ["Të dhënat e llogarisë"] = "Të dhënat e llogarisë",
        ["Email-i aktualisht nuk ndryshohet nga këtu"] = "Email-i aktualisht nuk ndryshohet nga këtu",
        ["Fshij llogarinë"] = "Fshij llogarinë",
        ["Ky veprim është i pakthyeshëm"] = "Ky veprim është i pakthyeshëm",
        ["Të gjitha të dhënat tuaja do të fshihen përgjithmonë"] = "Të gjitha të dhënat tuaja do të fshihen përgjithmonë",
        ["Fshij llogarinë time"] = "Fshi llogarinë time",
        ["A jeni i sigurt që doni të fshini llogarinë tuaj?"] = "A jeni i sigurt që doni të fshini llogarinë tuaj?",
        ["Ky veprim është i pakthyeshëm dhe të gjitha"] = "Ky veprim është i pakthyeshëm dhe të gjitha",
        ["të dhënat tuaja do të humbasin"] = "të dhënat tuaja do të humbasin",
        ["Po, fshije"] = "Po, fshije",
        ["Ndrysho fjalëkalimin"] = "Ndrysho fjalëkalimin",
        ["Fjalëkalimi aktual"] = "Fjalëkalimi aktual",
        ["Fjalëkalimi i ri"] = "Fjalëkalimi i ri",
        ["Konfirmo fjalëkalimin"] = "Konfirmo fjalëkalimin",
        ["Siguria e llogarisë"] = "Siguria e llogarisë",
        ["Ndrysho fjalëkalimin rregullisht për të mbrojtur"] = "Ndrysho fjalëkalimin rregullisht për të mbrojtur",
        ["llogarinë tënde nga qasjet e paautorizuara."] = "llogarinë tënde nga qasjet e paautorizuara.",
        ["Minimum 6 karaktere"] = "Minimum 6 karaktere",
        ["Mos e ndani me të tjerët"] = "Mos e ndani me të tjerët",
        ["Përdorni kombinime të forta"] = "Përdorni kombinime të forta",
        ["Tema"] = "Tema",
        ["Zgjidh pamjen e aplikacionit"] = "Zgjidh pamjen e aplikacionit",
        ["Light"] = "Çelët",
        ["Dark"] = "Errët",
        ["Gjuha"] = "Gjuha",
        ["Ndrysho gjuhën e ndërfaqes"] = "Ndrysho gjuhën e ndërfaqes",
        ["Shqip"] = "Shqip",
        ["English"] = "Anglisht"
    };

    private static readonly Dictionary<string, string> En = new()
    {
        // Sidebar
        ["dashboard"] = "Dashboard",
        ["products"] = "Products",
        ["categories"] = "Categories",
        ["users"] = "Users",
        ["reports"] = "Reports",
        ["settings"] = "Settings",
        ["logout"] = "Logout",

        // Dashboard
        ["dashboard_summary"] = "Quick overview of the IMS system.",
        ["total_products"] = "Total products",
        ["active_users"] = "Active users",
        ["low_stock"] = "Low stock products",
        ["recent_products"] = "Recent products",
        ["products_last_24h"] = "Products added in the last 24 hours",
        ["statistics"] = "Statistics",

        // Products
        ["Produktet"] = "Products",
        ["Shto Produkt"] = "Add Product",
        ["Search"] = "Search",
        ["Image"] = "Image",
        ["Emri"] = "Name",
        ["Kategoria"] = "Category",
        ["Çmimi"] = "Price",
        ["Stoku"] = "Stock",
        ["Veprimet"] = "Operations",
        ["Edit"] = "Edit",
        ["Delete"] = "Delete",
        ["Emri i produktit"] = "Product name",
        ["Sasia në stok"] = "Quantity in stock",
        ["Foto e produktit"] = "Product Image",
        ["Zgjidh Foto"] = "Select Image",
        ["Anulo"] = "Cancel",
        ["Ruaj Ndryshimet"] = "Save Changes",
        ["A je i sigurt që dëshiron ta fshish këtë produkt?"] = "Are you sure you want to delete this product?",
        ["Fshi Produktin"] = "Delete Product",
        ["Zgjidh kategorinë"] = "Select Category",
        ["Përshkrimi"] = "Description",
        ["Ruaj Produktin"] = "Save Product",

        // Users
        ["Përdoruesit"] = "Users",
        ["Veprim i rrezikshëm"] = "Dangerous decision",
        ["Ruaj"] = "Save",
        ["A je i sigurt që dëshiron ta fshish këtë user"] = "Are you sure you want to delete this user",
        ["Kujdes"] = "Alert",
        ["Kjo është llogarija me të cilën je aktualisht i loguar."] = "This is the account you are currently logged in with",
        ["Pas fshirjes do të bëhet"] = "After the deletion",
        ["logout automatik"] = "an automatic logout will ocur",
        ["dhe ky account nuk do të ekzistojë më."] = "and this account will not exist anymore.",
        ["Fshi"] = "Delete",

        // Category
        ["Kategoritë"] = "Categories",
        ["Shto Kategori"] = "Add Category",
        ["Produkte"] = "Products",
        ["Veprimi nuk u krye"] = "The action was not performed",
        ["Emri i kategorisë"] = "Category name",
        ["A je i sigurt që dëshiron ta fshish këtë kategori"] = "Are you sure you want to delete this category",
        

        //Reports
        ["Reports"] = "Reports",
        ["Produktet me stok të ulët"] = "Low stock products",
        ["Produkt"] = "Product",
        ["Kategori"] = "Category",
        ["Stok"] = "Stock",
        ["Nuk ka produkte me stok të ulët"] = "There are no low stock products",
        ["Numri i produkteve për kategori"] = "The number of products per category",
        ["Kategoria"] = "Category",
        ["Numri i produkteve"] = "The number of products",

        // Settings
        ["Cilësimet"] = "Settings",
        ["Llogaria"] = "Account",
        ["Preferencat"] = "Preferences",
        ["Fjalëkalimi"] = "Password",
        ["Të dhënat e llogarisë"] = "Account information",
        ["Email-i aktualisht nuk ndryshohet nga këtu"] = "This email currently can't be changed from here",
        ["Fshij llogarinë"] = "Delete account",
        ["Ky veprim është i pakthyeshëm dhe të gjitha"] = "This action is irreversible and all",
        ["të dhënat tuaja do të humbasin"] = "your data will be lost",
        ["Të gjitha të dhënat tuaja do të fshihen përgjithmonë"] = "All your data will be deleted forever",
        ["Fshij llogarinë time"] = "Delete my account",
        ["A jeni i sigurt që doni të fshini llogarinë tuaj?"] = "Are you sure you want to delete your account?",
        ["Ky veprim është i pakthyeshëm"] = "This action is irreversible",
        ["të dhënat tuaja do të humbasin"] = "your data will be lost",
        ["Po, fshije"] = "Delete it",
        ["Ndrysho fjalëkalimin"] = "Change password",
        ["Fjalëkalimi aktual"] = "Current password",
        ["Fjalëkalimi i ri"] = "New password",
        ["Konfirmo fjalëkalimin"] = "Confirm password",
        ["Siguria e llogarisë"] = "Account security",
        ["Ndrysho fjalëkalimin rregullisht për të mbrojtur"] = "Change your password regularly to protect",
        ["llogarinë tënde nga qasjet e paautorizuara."] = "your account from unauthorized access.",
        ["Minimum 6 karaktere"] = "Minimum 6 characters",
        ["Mos e ndani me të tjerët"] = "Do not share with others",
        ["Përdorni kombinime të forta"] = "Use strong combinations",
        ["Tema"] = "Theme",
        ["Zgjidh pamjen e aplikacionit"] = "Choose the appearance of the app",
        ["Light"] = "Light",
        ["Dark"] = "Dark",
        ["Gjuha"] = "Language",
        ["Ndrysho gjuhën e ndërfaqes"] = "Change language",
        ["Shqip"] = "Albanian",
        ["English"] = "English"
    };
}
