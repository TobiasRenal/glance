# Paket Windows x64

Gunakan PowerShell di folder proyek, Windows x64, dan .NET 10 SDK atau SDK yang kompatibel. Versi aplikasi dan paket mengikuti elemen `Version` di `Glance.csproj`. GitHub Actions memeriksa build mandiri pada push ke main dan pull request. Workflow tidak mengunggah installer atau membuat rilis.

## Uji lokal

```powershell
.\tools\Package-Glance.ps1 -UnsignedLocal
```

Skrip memasang CLI Velopack di `bin\packaging`, menyertakan runtime .NET, lalu membuat folder unik di `bin\dist`. Folder `app` berisi executable mandiri. Folder `packages` memuat installer dengan uninstaller, ZIP portabel, dan paket pembaruan. Skrip memeriksa isi arsip, versi dan SHA-256 paket terhadap feed, serta menyimpan `SHA256SUMS.txt`. Simpan build tanpa tanda tangan untuk pengujian lokal.

## Paket bertanda tangan

Siapkan sertifikat code signing yang tepercaya beserta private key di Windows Certificate Store milik pengguna dan SignTool dari Windows SDK. Jangan simpan file sertifikat privat di repo.

```powershell
Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert | Select-Object Subject, Thumbprint, NotAfter
.\tools\Package-Glance.ps1 -CertificateThumbprint '<thumbprint>'
```

Validasi tanda tangan installer dan Glance.exe. Uji pasang, buka, dan hapus aplikasi di Windows bersih. Gunakan dua versi berurutan untuk menguji pembaruan dan pastikan agenda lama tetap terbaca.

## Distribusi

Pembuatan paket tidak menerbitkan rilis. Saat rilis sudah disetujui, gunakan tag yang sesuai versi, tandai beta sebagai prarilis, dan sertakan installer bertanda tangan, `releases.win.json` serta berkas `*-full.nupkg` dari build yang sama. Versi beta dapat menerima prarilis. Paket portabel diperbarui manual.
