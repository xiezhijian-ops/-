using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WpfApp1.Entities;
using WpfApp1.Models;
using WpfApp1.Repository;


namespace WpfApp1.Repository
{
    internal class JccRepository:DbContext

    {
        private string strDb = "Data Source = D:\\C#\\工匠柜demo\\WpfApp1\\WpfApp1\\SqliteDemo\\sqlite.db";

        //public bool IsDbFileExists()
        //{
        //    提取路径中的文件部分（去掉 "Data Source = "）
        //    string dbPath = strDb.Replace("Data Source = ", "").Trim();
        //    bool exists = System.IO.File.Exists(dbPath);
        //    System.Diagnostics.Debug.WriteLine($"数据库文件是否存在：{exists}，路径：{dbPath}");
        //    return exists;
        //}


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!string.IsNullOrWhiteSpace(strDb))
            {
                optionsBuilder.UseSqlite(strDb);
            }
        }

        public DbSet<UserModel>? Users { get; set; }
        public DbSet<RoleModel>?Roles { get; set; }

        public DbSet<CabinetInfoModel>? CabinetInfos { get; set; }  
        public DbSet<ChemicalParaModel>? ChemicalParas { get; set; }
        public DbSet<HistoryModel>? Historys { get; set; }
    }
}
