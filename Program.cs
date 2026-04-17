using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassdanObject_6511_Pemrograman
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mahasiswa saya = new Mahasiswa();
            Mahasiswa kamu = new Mahasiswa();

            saya.Nim = "25.11.6538";
            saya.Nama = "ADYANANTA ARZAQA PURNAMA";
            saya.Ipk = 3.65f;

            kamu.Nim = "25.11.6590";
            kamu.Nama = "Cyra";
            kamu.Ipk = 3.89f;

            saya.Registrasi();
            saya.IsiKrs();

            kamu.Registrasi();
            kamu.IsiKrs();

            Console.ReadKey();
        }
    }
}