using Homestay.Application.DTOS.HomeStay;
using Homestay.Application.Interfaces.Repositories;
using Homestay.Application.Services;
using Homestay.Domain.Entities;
using Homestay.Ifrastructure.Data;
using Microsoft.Data.SqlClient;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Homestay.Ifrastructure.RepositoriesImplement
{
    public class HomeStayRepository : IHomeStayRepository
    {
        private DBFactory _dbFactory;
        public HomeStayRepository (DBFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }
        public async Task<HomeStayEntities> GetInfoHomeStay()
        {
            string query = @"select id,ten_homestay, mo_ta, dia_chi, so_dien_thoai, email_lien_he, hinh_anh, QR_Code, MoMo
                        from ql_hs_homestay";

            using var cmd = new MySqlCommand(query, _dbFactory.GetConnection, _dbFactory.GetTransaction);
            using var reader = await cmd.ExecuteReaderAsync();
            if(await reader.ReadAsync())
            {
                return new HomeStayEntities
                {
                    Id = reader["id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["id"]),
                    Ten_Home = reader["ten_homestay"] == DBNull.Value ? null : Convert.ToString(reader["ten_homestay"]),
                    Mo_Ta = reader["mo_ta"] == DBNull.Value ? null : Convert.ToString(reader["mo_ta"]),
                    Dia_Chi = reader["dia_chi"] == DBNull.Value ? null : Convert.ToString(reader["dia_chi"]),
                    SDT = reader["so_dien_thoai"] == DBNull.Value ? null : Convert.ToString(reader["so_dien_thoai"]),
                    Email_Home = reader["email_lien_he"] == DBNull.Value ? null : Convert.ToString(reader["email_lien_he"]),
                    Anh = reader["hinh_anh"] == DBNull.Value ? null : Convert.ToString(reader["hinh_anh"]),
                    QR_Code = reader["QR_Code"] == DBNull.Value ? null : Convert.ToString(reader["QR_Code"]),
                    MoMo = reader["MoMo"] == DBNull.Value ? null : Convert.ToString(reader["MoMo"]),
                };
            }
            return null;
        }

        public async Task UpdateAVTHomeStay(string anh)
        {
            string query = @"UPDATE ql_hs_homestay
                            SET hinh_anh = @anh
                            WHERE id = 1";
            using var cmd = new MySqlCommand(query, _dbFactory.GetConnection, _dbFactory.GetTransaction);
            cmd.Parameters.AddWithValue("@anh", anh);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task UpdateImgMoMoHomeStay(string anhMoMo)
        {
            string query = @"UPDATE ql_hs_homestay
                            SET MoMo = @anh
                            WHERE id = 1";
            using var cmd = new MySqlCommand(query, _dbFactory.GetConnection, _dbFactory.GetTransaction);
            cmd.Parameters.AddWithValue("@anh", anhMoMo);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task UpdateImgQRHomeStay(string anhQr)
        {
            string query = @"UPDATE ql_hs_homestay
                            SET QR_Code = @qr
                            WHERE id = 1";
            using var cmd = new MySqlCommand(query, _dbFactory.GetConnection, _dbFactory.GetTransaction);
            cmd.Parameters.AddWithValue("@qr", anhQr);
            await cmd.ExecuteNonQueryAsync();
            }

        public async Task UpdateInfoHomeStay(HomeStayEntities homeStay)
        {
            string query = @"UPDATE ql_hs_homestay
                            SET ten_homestay = @ten_Home, mo_ta = @mo_ta, dia_chi = @dia_chi, 
                            so_dien_thoai = @sdt, email_lien_he = @emai
                            WHERE id = 1";
            using var cmd = new MySqlCommand(query, _dbFactory.GetConnection, _dbFactory.GetTransaction);
            cmd.Parameters.AddWithValue("@ten_Home", homeStay.Ten_Home);
            cmd.Parameters.AddWithValue("@mo_ta", homeStay.Mo_Ta);
            cmd.Parameters.AddWithValue("@dia_chi", homeStay.Dia_Chi);
            cmd.Parameters.AddWithValue("@sdt", homeStay.SDT);
            cmd.Parameters.AddWithValue("@emai", homeStay.Email_Home);
            //cmd.Parameters.AddWithValue("@hinh_anh", homeStay.Anh);
            //cmd.Parameters.AddWithValue("@QR", homeStay.QR_Code);
            //cmd.Parameters.AddWithValue("@momo", homeStay.MoMo);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
