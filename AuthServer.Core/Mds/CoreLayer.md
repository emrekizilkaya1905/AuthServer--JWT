## Hangi Entityler Olacak?
UserRefreshToken,UserApp ve Product adinda 3 entity olacak.
UserApp, IdentityUser classindan miras alacak.
UserRefreshToken
Genelde AuthServerda butun controlleri tutuyoruz. Hem controlleri hemde icerisindeki datalardan ilgili datalari donuyor.(Kisisel proje)
Sirket icin sadece token isini yapar authserver.
## TokenDto ve ClientTokenDto
TokenDto,
Accesstoken,refreshtoken ve omurleri olacak.
ClientTokenDto, accessToken ve omurleri olacak.
Neden yok?
3 apimiz var. 1 tanesinde uyelik sistemi yok. Bu apiye client cleintin kensidi id ve secret olacak.
Clinet sinifini ve tokenserviceni dis dunyaya acmayacagiz.
## IauthenticationService
Direk olarak api ile haberlesecek. Bir response donecegiz.
Login islemlerini de yapacagiz.
## IUserService
User veritabinda iel iligili bir islem ama repository ile ilgili islem yapmaccayiroz. Cunku identity kutuphanesi zaten bunu sagliyor.
