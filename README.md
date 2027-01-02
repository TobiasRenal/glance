# Glance

**Sekilas aja, semuanya kelihatan.**

Jam berapa di Tokyo? Sore nanti perlu bawa payung? Baterai earbuds masih cukup buat perjalanan pulang?

Glance menaruh jawabannya di desktop Windows. Pilih widget yang kamu butuhkan, geser ke tempat yang pas, lalu lanjutkan harimu.

<p align="center">
  <img src="docs/preview/battery.png" width="412" alt="Baterai laptop, earbuds, mouse, dan keyboard"><br>
  <img src="docs/preview/world.png" width="200" alt="Jam dunia di empat kota">
  <img src="docs/preview/air.png" width="200" alt="Kualitas udara, UV, dan kelembapan di Jakarta"><br>
  <img src="docs/preview/storm.png" width="412" alt="Prakiraan per jam saat badai"><br>
  <img src="docs/preview/calendar.png" width="412" alt="Tanggal dan kalender bulanan">
</p>

*Cuplikan dari Glance dengan data contoh.*

**[Glance 0.1.2-beta](https://github.com/TobiasRenal/glance/releases/tag/v0.1.2-beta) sudah bisa dicoba.** Pilih [installer Windows](https://github.com/TobiasRenal/glance/releases/download/v0.1.2-beta/TobiasRenal.Glance-win-Setup.exe) atau [ZIP portable](https://github.com/TobiasRenal/glance/releases/download/v0.1.2-beta/TobiasRenal.Glance-win-Portable.zip) kalau mau langsung pakai tanpa instalasi.

Sudah pakai Glance dari installer? Buka **Pengaturan → Tentang → Cek pembaruan**. Setelah unduhan siap, keluar dari Glance lewat ikon di tray lalu buka lagi.

Beta ini belum ditandatangani secara digital. Windows bisa menampilkan **Unknown publisher**. Sebelum membuka file, cocokkan [checksum SHA-256](https://github.com/TobiasRenal/glance/releases/download/v0.1.2-beta/SHA256SUMS.txt) sesuai petunjuk di halaman rilis.

## Empat widget. Sesuka kamu.

### Baterai · Masih cukup buat satu lagu lagi?

Lihat daya laptop dan perangkat Bluetooth dalam satu tempat. Pilih lingkaran kecil, deretan persentase, atau daftar lengkap dengan nama perangkat. Arahkan kursor ke lingkaran untuk melihat detailnya.

Di 20–40%, lingkaran berubah kuning. Di bawah 20%, merah. Begitu kamu colok charger, hijau lagi. Estimasi waktu mengikuti pemakaian. Kalau muncul tanda strip, Windows atau perangkatmu belum memberikan angka baterai.

### Kalender · Hari ini mau ngapain?

Pilih tampilan tanggal, agenda, kalender bulanan, atau gabungkan jadwal dan kalender dalam satu kartu. Klik tanggal, tekan **+**, lalu masukkan tugas dan waktunya. Belum tahu jamnya? Pilih **Sepanjang hari**.

Klik lingkaran untuk menandai tugas selesai. Klik judulnya untuk mengedit, memindahkan jadwal, atau menghapusnya. Pilih **Hari ini** untuk kembali ke tanggal sekarang.

### Cuaca · Sebelum melangkah keluar

Klik kanan → **Pilih kota…**, lalu ketik minimal dua huruf. Kalender dan Cuaca memakai kota yang sama. Latar ikut berubah mengikuti waktu dan cuaca di sana.

Warna langit mengikuti waktu terbit dan terbenam matahari di kota pilihanmu, dari fajar sampai malam. Saat berawan, awan melintas pelan. Saat badai, hujan ditemani awan gelap dan kilat sesekali. Di malam cerah, bintang berpendar. Gerakan mengikuti pengaturan animasi Windows dan dijeda saat kartu tertutup penuh.

Lihat angin dan peluang hujan tertinggi dalam enam jam ke depan, cek waktu matahari terbit atau terbenam, atau buka prakiraan per jam dan lima hari. Di **Pengaturan → Cuaca → Satuan suhu**, pilih °C atau °F untuk Cuaca dan Kalender. Angin tetap dalam km/jam. Waktu mengikuti lokasi pilihanmu.

Pilih **Ringkasan** untuk suhu, peluang hujan, dan angin. Ingin cek kualitas udara? Klik kanan → **Tampilan cuaca → Kecil · Kondisi udara** untuk melihat US AQI, indeks UV, dan kelembapan. Tanda strip berarti data belum tersedia. Data kualitas udara dan UV berasal dari [CAMS lewat Open-Meteo](https://open-meteo.com/en/docs/air-quality-api).

Nama kota dicari secara offline dari kota terdekat dalam radius 75 km. Di luar jangkauan, kartu menampilkan **Cuaca lokal**. Prakiraan tetap mengikuti koordinat perangkat. Daftar nama dan koordinat di `Cities.tsv` diambil dari [GeoNames cities15000](https://download.geonames.org/export/dump/cities15000.zip) dengan [lisensi CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).

Mau cuaca di tempat kamu berada? Nyalakan **Lokasi otomatis** di **Pengaturan → Cuaca**. Fitur ini awalnya mati. Saat aktif, Glance meminta lokasi dari Windows, membulatkan koordinat ke dua angka desimal, lalu menggunakannya untuk prakiraan dan cache lokal. Kalau lokasi tidak tersedia, Glance memakai kota manual jika ada. Pilih kota untuk kembali ke mode manual.

Cuaca diperbarui tiap 15 menit. Kalau koneksi putus, Glance menampilkan data terakhir yang usianya maksimal 24 jam, lengkap dengan label **Cache** dan waktu pembaruan. Glance mencoba lagi 10 menit kemudian.

### Jam · Satu meja, empat zona waktu

Pilih analog klasik, analog minimalis, digital, atau empat jam dunia dalam kotak maupun satu baris. Klik kanan → **Kota jam** untuk mengganti kota. Format 12/24 jam dan jarum detik bisa kamu atur di **Pengaturan → Jam**. Kota yang sudah disimpan tetap bisa dipakai saat offline.

Butuh pengingat? Buka **Alarm dan timer…** lewat Jam atau ikon Glance. Alarm mengikuti waktu lokal Windows. Timer bisa dijeda dan dilanjutkan. Menyembunyikan Jam tetap membiarkan keduanya aktif. Glance tidak membangunkan PC. Pengingat yang terlewat muncul saat PC aktif atau Glance dibuka lagi.

## Bikin desktop terasa pas

1. Klik kanan widget atau ikon Glance di area notifikasi Windows. Buka **Pilih widget**.
2. Pilih **Atur widget**. Geser kartu dan ikuti garis biru untuk melihat posisi akhirnya. Saat dilepas, kartu merapat ke grid atau kartu di dekatnya dengan jarak 12 piksel logis.
3. Tarik pojok kanan bawah Baterai, Cuaca, atau Jam untuk berganti ukuran. Cuaca dan Jam mengingat tampilan kecil terakhir. Untuk Kalender, pilih tampilan lewat klik kanan.
4. Tekan **−** untuk menyembunyikan kartu tanpa menghapus datanya. Klik **Selesai** untuk mengunci kembali posisi yang sebelumnya dikunci.

Di **Pengaturan → Umum**, pilih tema **Sistem**, **Terang**, atau **Gelap** dan atur apakah Glance dibuka saat masuk Windows. Klik kanan masing-masing widget untuk mengubah tampilan atau mengunci posisinya.

Semua widget tersembunyi? Buka **Pilih widget** dari ikon Glance di area notifikasi. Klik kiri ikon untuk menampilkan atau menyembunyikan Baterai. Pintasannya **Ctrl + Alt + Shift + B** kalau tersedia.

## Jalankan di Windows

Glance dibuat dengan C# dan WPF. Untuk menjalankan kode sumber, siapkan Windows 10 versi 2004 atau lebih baru dan .NET 10 SDK. Efek kaca buram dengan sudut membulat tersedia di Windows 11 yang mendukungnya. Konfigurasi lain memakai latar transparan.

Buka PowerShell di folder proyek, lalu jalankan

```powershell
dotnet run
```

Glance hanya berjalan satu kali per sesi Windows. Sebelum menjalankan build baru, klik kanan ikon Glance → **Keluar dari Glance**. Untuk langsung membuka Jam atau Kalender, gunakan `dotnet run -- --add-clock` atau `dotnet run -- --add-calendar`.

## Versi dan pembaruan

Setelah instalasi selesai, layar **Glance berhasil diinstal** muncul sekali. Pilih **Mulai gunakan Glance** atau tekan Enter untuk membuka widget. Saat dibuka lagi atau setelah diperbarui, Glance langsung menampilkan desktop seperti biasa.

<img src="docs/preview/settings-3.png" width="285" alt="Halaman Tentang Glance">

Versi aplikasi ada di **Pengaturan → Tentang**. Versi yang dipasang lewat installer memeriksa GitHub saat dibuka dan setiap hari selama aktif. Kalau ada versi baru, Glance mengunduhnya di latar belakang dan memasangnya saat aplikasi dibuka ulang. Build lokal dan paket portabel bisa dijalankan tanpa pemeriksaan otomatis.

Untuk menghapus versi terpasang, pilih **Glance** di daftar aplikasi Windows lalu pilih **Uninstall**. Data pribadi tetap ada di folder lokal.

Lihat [catatan perubahan](CHANGELOG.md) dan [cara membuat paket Windows](docs/BUILD.md).

## Yang tersimpan di PC kamu

Pengaturan (`settings.json`), tugas (`agenda.json`), dan cache cuaca (`weather.json`) ada di `%LOCALAPPDATA%\BatteryWidget`. Tugas tidak disinkronkan ke kalender lain dan tetap ada saat pengaturan direset. Mengganti atau menghapus kota cuaca akan membersihkan cache.

Pencarian kota mengirim teks pencarian ke [Open-Meteo Geocoding](https://open-meteo.com/en/docs/geocoding-api). Kalender dan Cuaca menggunakan koordinat kota pilihanmu untuk mengambil prakiraan dari [Open-Meteo](https://open-meteo.com/).

Glance memakai SF Pro Text dan SF Pro Display kalau sudah terpasang. Alternatifnya, [Inter 4.1](https://github.com/rsms/inter/releases/tag/v4.1) sudah disertakan dengan [lisensi SIL Open Font](Fonts/LICENSE.txt). Buka ulang Glance setelah mengganti font sistem.

Kode Glance menggunakan [lisensi MIT](LICENSE). Font, data kota, dan komponen lain mengikuti [lisensi masing-masing](THIRD-PARTY.md).

## Buat yang suka ngulik

Jalankan pengujian dengan layar aktif dan widget terlihat. Skrip membuka empat widget sementara dengan pengaturan terpisah, lalu menutupnya setelah selesai.

```powershell
.\tools\Measure-Glance.ps1 -Regression -Seconds 100 -Cycles 40
```

Lihat hasil tes, contoh render, dan `metrics.csv` di `bin\Perf-*\bin\Run`. Untuk mengukur kondisi diam selama satu jam, gunakan `-Seconds 3600 -Cycles 0`. Untuk memantau proses yang sedang berjalan, gunakan `.\tools\Watch-GlanceMemory.ps1 -ProcessId <PID> -Minutes 120` dan ganti `<PID>` dengan ID proses Glance.

Baca [catatan performa](PERFORMANCE.md) untuk hasil pengukuran dan batasan tes.
