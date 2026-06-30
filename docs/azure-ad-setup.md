# Azure AD App Registration Kurulum Kilavuzu

Bu kilavuz, ExchangeReport uygulamasinin Microsoft Graph API'ye erisebilmesi icin Azure AD'de gerekli yapilandirmayi anlatir.

---

## On Kosullar

- Azure AD tenant'inizda Global Administrator veya Application Administrator rolu
- Exchange Online kullanilan bir Microsoft 365 tenant'i

---

## Adim 1: App Registration Olustur

1. [portal.azure.com](https://portal.azure.com) adresine gidin
2. **Azure Active Directory** -> **App registrations** -> **New registration**
3. Ayarlar:
   - **Name:** `ExchangeReport`
   - **Supported account types:** `Accounts in this organizational directory only`
   - **Redirect URI:** Bos birakin (kullanici girisi yok)
4. **Register** butonuna tiklayin

---

## Adim 2: API Izni Ekle

1. Olusturulan uygulamada **API permissions** -> **Add a permission**
2. **Microsoft Graph** -> **Application permissions**
3. Arama kutusuna `Reports.Read.All` yazin ve secin
4. **Add permissions** butonuna tiklayin
5. **Grant admin consent for [Tenant]** butonuna tiklayin -- bu adim zorunludur

> **Not:** "Grant admin consent" yapilmadan uygulama API cagrisi yapamaz.

---

## Adim 3: Client Secret Olustur

1. **Certificates & secrets** -> **New client secret**
2. Ayarlar:
   - **Description:** `ExchangeReport-Secret`
   - **Expires:** Ihtiyaciniza gore secin (orn. 24 months)
3. **Add** butonuna tiklayin
4. **Value sutunundaki degeri hemen kopyalayin** -- sayfadan ayrildikuntan sonra bir daha goremazsiniz

---

## Adim 4: Kimlik Bilgilerini Topla

App registration'in **Overview** sayfasindan su degerleri alin:

| Deger | Nerede Bulunur |
|-------|---------------|
| **Tenant ID** | Overview -> Directory (tenant) ID |
| **Client ID** | Overview -> Application (client) ID |
| **Client Secret** | Adim 3'te kopyaladiginiz value |

---

## Adim 5: appsettings.json Guncelle

`ExchangeReport/appsettings.json` dosyasini acin ve su bolumu doldurun:

```json
{
  "AzureAd": {
    "TenantId":     "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
    "ClientId":     "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
    "ClientSecret": "buraya-client-secret-value"
  }
}
```

---

## Adim 6: Uygulamayi Baslat ve Test Et

```bash
cd ExchangeReport
dotnet run
```

Tarayicida `https://localhost:PORT/` adresini acin.

**Basarili:** Dashboard sayfasi mail istatistiklerini gosteriyor.

**Hata:** Eger `403 Forbidden` veya `Unauthorized` aliyorsaniz:
- API permissions'da "Grant admin consent" yapildigindan emin olun
- Client Secret'in dogru kopyalandigini kontrol edin
- TenantId ve ClientId'nin dogru oldugunu kontrol edin

---

## Guvenlik Notlari

- `appsettings.json` dosyasini version control'e (git) **commit etmeyin**
- Production ortaminda Azure Key Vault veya environment variables kullanin
- Client Secret'in expiry tarihini takip edin ve yenileyin

---

## Gerekli Izinler Ozeti

| Izin | Tip | Aciklama |
|------|-----|----------|
| `Reports.Read.All` | Application | Exchange Online mail raporlarini okuma |
