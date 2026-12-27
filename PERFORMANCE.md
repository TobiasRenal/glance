# Performa Glance

## Pemantauan dua jam · 27 Desember 2026

Sebelum perubahan distribusi, proses Glance berjalan selama 7.224 detik dengan 121 sampel. Working set rata-rata 137,87 MiB, puncak 160,56 MiB, dan akhir 144,73 MiB. Private commit mencapai puncak 82,36 MiB. Dibandingkan sepuluh sampel setelah pemanasan, rata-rata sepuluh sampel terakhir turun 3,23 MiB untuk working set, naik 3,36 MiB untuk private commit, dan turun 10,3 handle. Sampel ini belum cukup untuk menyingkirkan kebocoran lambat.

Versi beta membagi satu permintaan prakiraan untuk dua kartu yang meminta kota sama secara bersamaan. Cache dan preferensi memakai stream untuk menghindari salinan string JSON. Pengujian terpisah dengan empat widget dan 10 siklus simulasi mencatat working set 150,83 MiB dan private commit 75,46 MiB dalam sampel 20 detik. Durasi dan beban kedua tes berbeda sehingga pengurangan RAM total belum bisa disimpulkan.

## Phase 7 · 27 Desember 2026

Layar uji 1920 × 1200, 60 Hz, 120 DPI (125%). Angka CPU memakai satu prosesor logis sebagai 100%. Sampel ini memakai build Release, empat widget, Jam analog, dan hujan simulasi.

| Skenario | Durasi | CPU rata-rata | Working set | Private commit |
| --- | ---: | ---: | ---: | ---: |
| Sebelum optimasi, target 60 fps | 10,01 dtk | 67,42% | 149,93 MiB | 74,98 MiB |
| Setelah optimasi, uji daya dan 40 siklus | 20,02 dtk | 63,91% | 148,63 MiB | 75,46 MiB |
| Build akhir, uji regresi dan 10 siklus | 20,04 dtk | 62,68% | 151,75 MiB | 77,49 MiB |

Durasi di tabel hanya mencakup bagian pengukuran saat widget diam dengan animasi berjalan. Kondisi laptop dan aktivitas Bluetooth berbeda antarpercobaan. Penghematan RAM total belum terbukti.

### Animasi dan daya

Ketika seluruh kartu tertutup area klien satu jendela biasa, Glance menjeda animasi Jam dan Cuaca secara terpisah. Saat kembali terlihat, Jam mengikuti waktu aktual. Langit kembali mengikuti data Cuaca. Alarm tetap dijadwalkan.

Uji akhir mencatat 59,9–60,0 perubahan posisi per detik di WPF. Pada percobaan daya, hasilnya 53,6–56,0. Setiap adegan diukur tiga detik. Angka ini mengukur posisi animasi, bukan jumlah frame yang sampai ke panel.

Untuk mengulang pengukuran, jalankan perintah ini di PowerShell.

```powershell
.\tools\Measure-Glance.ps1 -Regression -Power -Seconds 20 -Cycles 40
```

Salinan uji mengendalikan status tertutup secara simulasi agar hasil tidak bergantung pada jendela lain. File `power.csv` mencatat empat blok 30 detik dengan urutan terlihat, tertutup, tertutup, terlihat. CPU dihitung dari selisih waktu proses antara sampel pertama dan terakhir per blok, lalu dirata-ratakan per kondisi.

| Status simulasi | CPU proses | Daya seluruh laptop |
| --- | ---: | ---: |
| Terlihat | 59,21% | 16,49 W |
| Tertutup | 6,41% | 21,35 W |

CPU proses turun sekitar 89% ketika kedua animasi dijeda. Daya baterai berfluktuasi dan mencakup aplikasi lain. Pengaruh animasi terhadap daya laptop belum bisa dipisahkan dari beban lain. Ulangi dengan kecerahan tetap, tanpa charger, dan beban latar stabil.

### Cakupan tes

- Pengujian dua jendela Windows pada 125% mendeteksi kartu uji 250 × 250 piksel tertutup penuh. Saat sisi kiri kartu terlihat lagi sejauh 63 piksel, status tertutup kembali nonaktif.
- TWS fisik terdeteksi di Windows dan widget pada 100%, hilang setelah disconnect, lalu muncul lagi pada 100% setelah tersambung. Interval pengecekan sekitar dua detik.
- Dalam 40 siklus penambahan dan penghapusan mouse serta earbuds simulasi, heap setelah koleksi berkisar 4.374–4.401 KiB dari siklus 10 sampai 40. Jumlah handle berada di 569–572. Tidak ada kartu tertinggal.
- Simulasi suspend, resume otomatis dan interaktif, penguncian sesi, alarm terlambat, serta pemulihan taskbar lulus. Sleep dan hibernate fisik belum diuji.
- Pencarian koordinat contoh Bandung, Jakarta, Surabaya, Denpasar, Makassar, Medan, Tokyo, London, dan Sydney sesuai. Titik di laut menghasilkan label cadangan. Ini menguji daftar kota offline, bukan akurasi sensor.
- Uji grid dengan titik asal negatif dan lima skala, serta render 100–200% lulus. Pengujian lintas laptop dan monitor fisik masih diperlukan.

### Pemantauan memori

Gunakan `.\tools\Watch-GlanceMemory.ps1 -ProcessId <PID> -Minutes 120`. Log di `bin\Memory-<PID>.csv` mencatat sampel per menit. Saat selesai, file JSON pendamping menandai apakah durasi terpenuhi dan membandingkan rata-rata sepuluh sampel awal sesudah pemanasan dengan sepuluh sampel terakhir. Jika proses berhenti sebelum waktunya, `complete` bernilai `false`. Tren yang meningkat perlu diuji ulang dengan beban yang sama.

## Arsip pengukuran sebelumnya

## Four-widget Release samples · 26 December 2026

The isolated Windows probe used four visible widgets, the default analog clock and no physical Bluetooth devices reporting power. CPU is the percentage of one logical processor. The measurements have different durations and are indicative. No user settings were used.

| Scenario | Duration | Mean CPU | Working set | Private commit |
| --- | ---: | ---: | ---: | ---: |
| Original animated hands, no city | 30.05 s | 23.710% | 129.94 MiB | 64.05 MiB |
| Frame-limited hands, no city | 75.11 s | 10.567% | 131.07 MiB | 64.71 MiB |
| Updated hands and animated rain after regression checks | 30.04 s | 18.413% | 143.32 MiB | 71.27 MiB |

The second run reported 37.99 MiB private working set at the 65-second sample. In the rain run, managed heap after collection measured 4000 KiB at cycle 10 and 3992 KiB at cycle 20. Handles went from 550 to 547. This is a short check, not a multi-hour leak assessment. Power callbacks and TaskbarCreated were simulated. The probe did not suspend the machine, restart Explorer or physically reconnect Bluetooth.

## Local Release comparison

Each run used the same Windows machine, a fresh settings file, a visible widget and zero connected Bluetooth devices. After a six-second warmup the probe sampled idle use every ten seconds for 100 seconds. The baseline included the local Bluetooth disconnect changes. The comparison predates the additional guard for missing Bluetooth container IDs, a path these idle runs did not exercise.

| Metric | Before | After |
| --- | ---: | ---: |
| Process CPU, one logical processor | 0.499% | 0.311% |
| Mean total working set | 113.18 MiB | 109.96 MiB |
| Mean private committed memory | 52.61 MiB | 50.93 MiB |
| Private working set, single sample around one minute | 23.18 MiB | 17.32 MiB |
| Power reads in first six seconds | 6 | 2 |
| Power reads during idle | 5 | 2 |
| Bluetooth scans during idle | 1 | 0 |

Only the private working set fell below the 50 MiB target. Shared pages count toward total working set. The private working set snapshots were taken at slightly different times. Results are individual observations, with the 100-second window covering one old fallback scan and no new fallback scan. Avoid extrapolating the CPU difference to a full day. No watt-hour measurements were taken.

## Simulated device churn

Each cycle showed a mouse and earbuds and then removed both. These numbers were taken after forced collections in the probe only.

| Cycle | Managed heap (KiB) | Process handles | Private commit (KiB) |
| ---: | ---: | ---: | ---: |
| 10 | 2210 | 524 | 61360 |
| 20 | 2227 | 522 | 63060 |
| 30 | 2204 | 513 | 60868 |
| 40 | 2204 | 513 | 63188 |

The first removed earbud tile was collectible. No stale tiles remained. The probe checked timer and watcher shutdown on hide and successful resume with a tray icon. Private commit was higher after UI activity than at idle. This short test cannot exclude slow native leaks, problems in real Bluetooth drivers or gradual growth over hours.

See [the benchmark instructions](README.md#buat-yang-suka-ngulik) for reproduction and an hour-long idle configuration.

## Additional idle run

The final build stayed up for a 200.32-second idle sample. The probe counted five power reads and one fallback Bluetooth scan after warmup. Mean CPU was 0.156% of one logical processor, mean working set was 110.54 MiB and mean private commit was 50.29 MiB. The private working set snapshot was 21.24 MiB. This run covered the three-minute Bluetooth fallback interval. Multi-hour stability remains unverified.
