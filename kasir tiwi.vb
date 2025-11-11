#include <iostream>
#include <String>
#include <iomanip>
#include <fstream>
Using namespace std;

//====================
// Struct Data Barang
//====================
struct Barang {
    String kode;
    String nama;
    int harga;
    int stock;

};

//====================
// Variable Globals
//====================
Const int MAX_BARANG = 100;
Barang daftarBarang[MAX_BARANG];
int JumlahBarang = 0;

//====================
//Deklarasi Fungsi
//====================
void dataAwal();
void tambahanBarang();
void tampilBarang();
void ubahBarang();
void hapusBarang();
void transaksi();
void cariBarangByNama();
void urutkanBarang();
void simpanKeFile();

//===================
// Fungsi Utama
//===================
int main() {
    dataAwal(); // isi data bawaan

    int pilihan;
    Do {
        cout << "\n=== SISTEM KASIR MINI TOKO SEMBAKO ===\n";
        cout << "1. Tambah Barang\n";
        cout << "2. Lihat Daftar Barang\n";
        cout << "3. Ubah Barang\n";
        cout << "4. Haous Barang\n"
        cout << "5. Transaksi Pembelian\n";
        cout << "6. Cari Barang Berdasarkan Nama\n";
        cout << "7. Urutkan Baran Berdasarkan Harga\n";
        cout << "8. Simpan Data Ke File (.txt)\n";
        cout << "0. Keluar\n";
        cout << "Pilih Menu: ";
        cin >> pilihan;

        switch(pilihan) {
            Case 1 : tambahBarang(); break;
            Case 2 : tampilBarang(); break;
            Case 3 : ubahBarang(); break;
            Case 4 : hapusBarang(); break;
            Case 5 : transaksi(); break;
            Case 6 : cariBarangByNama(); break;
            Case 7 : urutkanBarang(); break;
            Case 8 : simpanKeFile(); break;
            Case 0 : cout << "Terimakasih Telah Menggunakan Sistem Kasir!\n";
            Default: cout << "Pilihan Tidak Valid\n";
        }
    } while (pilihan != 0);

    Return 0;
}

//==================
// Fungsi: Data Awal Barang
//==================
void dataAwal() {
    daftarBarang[0] = {"B001", "Beras 5kg", 65000,20};
    daftarBarang[1] = {"B002", "Guls Pasir", 16000, 30};
    daftarBarang[2] = {"b003", "Minyak Goreng 1l", 17000, 25};
    daftarBarang[3] = {"B004", "Telur Ayam 1kg", 28000, 15};
    daftarBarang[4] = {"B005", "Sabun Mandi", 6000, 40};
    daftarBarang[5] = {"B006", "Shampoo Sachet", 2000, 50};
    daftarBarang[6] = {"B007", "Teh Celup", 8000, 25};
    daftarBarang[7] = {"B008", "Kopi Sachet", 2000, 60};
    daftarBarang[8] = {"B009", "Susu Kental Manis", 12000, 20};
    daftarBarang[9] = {"B010", "Air Mineral 600ml", 4000, 70};
}

//===============
// Fungsi Tambah Barang
//===============
void tambahanBarang(){
    If (JumlahBarang >= MAX_BARANG) {
        cout << "Data barang penuh!\n";
        Return;
    }
    Barang b;
    cout << "\nMasukkan Kode Barang : ";
    cin >> b.kode;
    cout << "Masukkan Nama Barang : ";
    cin.ignore();
    getline(cin, b.nama);
    cout << "Masukkan Harga Barang : ";
    cin >> b.harga;
    cout << "Masukkan Stok Barang";
    cin >> b.stok;

    daftarBarang[jumlahBarang] = b;
    jumlahBarang++;

    cout << "Barang Berhasil ditambahkan!\n";
}

//===============
// Fung Tampilkan Barang
//===============
void tampilBarang() {
    cout << "\n=== DAFTAR BARANG TOKO SEMBAKO ===\n";
    If (jumlahBarang == 0) {
        cout << "Belum ada data barang.\n";
        Return;
    }

    cout << left << setw(10) << "Kode"
         << setw (25) << "Nama Barang"
         << setw (10) << "Harga"
         << setw (6) << "Stok" << endl;
    cout << "---------------------------------------------------------\n";

    For (int i = 0; i < jumlahBarang; i++) {
        cout << left << setw(10) << daftarBarang[i].kode
             << setw(25) << daftarBarang[i].nama
             << setw(10) << daftarBarang[i].harga
             << setw(6) << daftarBarang[i].stok << endl;

    }
}

//===============
// Fungsi Cari Barang By Kode
//===============

int cariBarang(String kode) {
    For (int i = 0; i < jumlahBarang; i++) {
        If (daftarBarang[i].kode == kode)
            Return i;
    }
    Return -1;
}

//===============
// Fungsi Ubah Barang
//===============
void ubahBarang() {
    String kode;
    cout << "\nMasukkan kode barang yang ingin diubah: ";
    cin >> kode;

    int index = cariBarang(kode);
    If (index == -1) {
        cout << "Barang tidak ditemukan!\n";
        Return;
    }

    cout << "Masukkan nama baru: ";
    cin.ignore();
    getline(cin, daftarBarang[index].nama);
    cout << "Masukkan harga baru: ";
    cin >> daftarBarang[index].harga;
    cout << "Masukkan stok baru: ";
    cin >> daftarBarang[index].stok

    cout << "Data barang berhasil diubah!\n";

]

//===============
// Fungsi Hapus Barang
//===============
void haousBarang() {
    String kodo;
    cout << "\nMasukkan kode barang yang ingin dihapus; ";
    cin >> kode;

    int index = cariBarang(kode);
    If (index == -1) {
        cout << "Barang tidak ditemukan!\n";
        Return;
    }
    For (int i = index; i <jumlahBarang - 1; i++) {
        daftarBarang[i] = daftarBarang[i +] 1;
    }
    jumlahBarang--;
    
    cout << "Barang berhasil dihapus!\n";
}

//===============
// Fungsi Transaksi Pembelian
//===============
void transaksi() {
    cout << "Belum ada data barang untuk transaksi.\n";
    Return;
}

String kode;
int jumlahBeli;
int total = 0;

cout << "\n=== TRANSAKSI PEMBELIAN ===\n";

While (True) {
    cout << "Masukkan kode barang (atau 0 untuk selesai); ";
    cin >> kode;
    If (kode == "0") break;

    int index = cariBarang(kode);
    If (index == -1) {
        cout << "Barang tidak ditemukan!\n";
        Continue Do;
    }

    cout << :  "Masukkan jumlah yang dibeli ";
    cin >> jumlahBeli;

    If (jumlahBeli > daftarBarang[index].stok) [
        cout << "stok tidak mencukupi!\n";
        Continue Do;
    }
    
    int subtotal = daftarBarang [index].harga * jumlahBeli;
    total += subtotal;
    daftarBarang[index].stok -= jumlahBeli;

    cout << "Subtotal: Rp" << subtotal << endl;
}

//===============
// Fungsi Cari Barang By Nama
//===============
void cariBarangByNama() {
    String namaCari;
    cout << "\nMasukkan nama barang yang ingin dicari: ";
    cin.ignore();
    getline(cin, namaCari);
    bool ditemukan = False;
    
    cout << "\nHasilpencarian untuk '" << namaCari << "':\n";
    For (int i = 0; i < jumlahBarang; i++) {
         If (daftarBarang[i].nama.find(namaCari) != strimg:npos) {
            cout << daftarBarang[i].kode << " - "
                 << daftarBarang[i].nama << " (Rp)" << daftarBarang[i].harga
                 << ", stok: " << daftarBarang[i].stok << ")\n";
            ditemukan = True;
         
        }
    }

    If (!ditemukan) cout << "Barang tidak ditemukan.\n";
}

//================
// Fungsi Urutkan Barang
//================
void urutkanBarang() {
    