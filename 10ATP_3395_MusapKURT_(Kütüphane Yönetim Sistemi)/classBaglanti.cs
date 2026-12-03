using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10ATP_3395_MusapKURT__Kütüphane_Yönetim_Sistemi_
{
    class classBaglanti
    {
        // Access veritabanı bağlantısı
        public OleDbConnection baglanti =
            new OleDbConnection(
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=Kutuphane.accdb");
    }
    
}
