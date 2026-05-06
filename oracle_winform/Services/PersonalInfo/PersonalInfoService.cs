using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using oracle_winform.Models;
using System.Data;

namespace oracle_winform.Services.PersonalInfo
{
    public class PersonalInfoService : IPersonalInfoService
    {
        private readonly IOracleService _oracleService;

        public PersonalInfoService(IOracleService oracleService)
        {
            _oracleService = oracleService;
        }

        public async Task<PersonalInfoModel?> GetPatientPersonalInfoAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var connection = _oracleService.GetConnection();
                    if (connection == null || connection.State != ConnectionState.Open)
                        throw new InvalidOperationException("Database connection is not open");
                    using var command = new OracleCommand("ADMIN_HOSPITAL.PKG_PATIENT_INFO.sp_GetBenhNhanPersonalInfo", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    var cursorParam = new OracleParameter("p_cursor", OracleDbType.RefCursor);
                    cursorParam.Direction = System.Data.ParameterDirection.Output;
                    command.Parameters.Add(cursorParam);

                    
                    command.ExecuteNonQuery();

                    using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();
                    if (reader.Read())
                    {
                        return MapPatientRow(reader);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Get patient personal info error: {ex.Message}");
                }

                return null;
            });
        }

        public async Task<PersonalInfoModel?> GetEmployeePersonalInfoAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    var connection = _oracleService.GetConnection();
                    if (connection == null || connection.State != ConnectionState.Open)
                        throw new InvalidOperationException("Database connection is not open");

                    using var command = new OracleCommand("ADMIN_HOSPITAL.PKG_EMPLOYEE_INFO.sp_GetNhanVienPersonalInfo", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    var cursorParam = new OracleParameter("p_cursor", OracleDbType.RefCursor);
                    cursorParam.Direction = System.Data.ParameterDirection.Output;
                    command.Parameters.Add(cursorParam);
                   
                    command.ExecuteNonQuery();

                    using var reader = ((OracleRefCursor)cursorParam.Value).GetDataReader();
                    if (reader.Read())
                    {
                        return MapEmployeeRow(reader);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Get employee personal info error: {ex.Message}");
                }

                return null;
            });
        }

        public async Task UpdatePatientPersonalInfoAsync(PersonalInfoModel patient)
        {
            await Task.Run(() =>
            {
                try
                {
                    var connection = _oracleService.GetConnection();
                    if (connection == null || connection.State != ConnectionState.Open)
                        throw new InvalidOperationException("Database connection is not open");
                    using var command = new OracleCommand("ADMIN_HOSPITAL.PKG_PATIENT_INFO.sp_UpdateBenhNhanPersonalInfo", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    command.Parameters.Add("p_so_nha", patient.SoNha ?? (object)DBNull.Value);
                    command.Parameters.Add("p_ten_duong", patient.TenDuong ?? (object)DBNull.Value);
                    command.Parameters.Add("p_quan_huyen", patient.QuanHuyen ?? (object)DBNull.Value);
                    command.Parameters.Add("p_tinh_tp", patient.TinhTp ?? (object)DBNull.Value);
                    command.Parameters.Add("p_tien_su_benh", patient.TienSuBenh ?? (object)DBNull.Value);
                    command.Parameters.Add("p_tien_su_benh_gd", patient.TienSuBenhGd ?? (object)DBNull.Value);
                    command.Parameters.Add("p_di_ung_thuoc", patient.DiUngThuoc ?? (object)DBNull.Value);

                    
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Update patient personal info error: {ex.Message}");
                }
            });
        }

        public async Task UpdateEmployeePersonalInfoAsync(PersonalInfoModel employee)
        {
            await Task.Run(() =>
            {
                try
                {
                    var connection = _oracleService.GetConnection();
                    if (connection == null || connection.State != ConnectionState.Open)
                        throw new InvalidOperationException("Database connection is not open"); 
                    using var command = new OracleCommand("ADMIN_HOSPITAL.PKG_EMPLOYEE_INFO.sp_UpdateNhanVienPersonalInfo", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    command.Parameters.Add("p_que_quan", employee.QueQuan ?? (object)DBNull.Value);
                    command.Parameters.Add("p_so_dt", employee.SoDt ?? (object)DBNull.Value);

                    
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Update employee personal info error: {ex.Message}");
                }
            });
        }

        private PersonalInfoModel MapPatientRow(OracleDataReader reader)
        {
            System.Diagnostics.Debug.WriteLine("---");

            System.Diagnostics.Debug.WriteLine(reader.IsDBNull(reader.GetOrdinal("SO_NHA")) ? null : reader.GetString(reader.GetOrdinal("SO_NHA")));
            return new PersonalInfoModel
            {
                MaBn = reader.GetInt32(reader.GetOrdinal("MA_BN")),
                TenBn = reader.GetString(reader.GetOrdinal("TEN_BN")),
                Phai = reader.GetInt32(reader.GetOrdinal("PHAI")) == 0 ? "Nữ" : "Nam",
                NgaySinh = reader.GetDateTime(reader.GetOrdinal("NGAY_SINH")),
                Cccd = reader.GetString(reader.GetOrdinal("CCCD")),
                SoNha = reader.IsDBNull(reader.GetOrdinal("SO_NHA")) ? null : reader.GetString(reader.GetOrdinal("SO_NHA")),
                TenDuong = reader.IsDBNull(reader.GetOrdinal("TEN_Duong")) ? null : reader.GetString(reader.GetOrdinal("TEN_Duong")),
                QuanHuyen = reader.IsDBNull(reader.GetOrdinal("QUAN_HUYEN")) ? null : reader.GetString(reader.GetOrdinal("QUAN_HUYEN")),
                TinhTp = reader.IsDBNull(reader.GetOrdinal("TINH_TP")) ? null : reader.GetString(reader.GetOrdinal("TINH_TP")),
                TienSuBenh = reader.IsDBNull(reader.GetOrdinal("TIEN_SU_BENH")) ? null : reader.GetString(reader.GetOrdinal("TIEN_SU_BENH")),
                TienSuBenhGd = reader.IsDBNull(reader.GetOrdinal("TIEN_SU_BENH_GD")) ? null : reader.GetString(reader.GetOrdinal("TIEN_SU_BENH_GD")),
                DiUngThuoc = reader.IsDBNull(reader.GetOrdinal("DI_UNG_THUOC")) ? null : reader.GetString(reader.GetOrdinal("DI_UNG_THUOC")),
            };
        }

        private PersonalInfoModel MapEmployeeRow(OracleDataReader reader)
        {
            return new PersonalInfoModel
            {
                MaNv = reader.GetInt32(reader.GetOrdinal("MA_NV")),
                HoTen = reader.GetString(reader.GetOrdinal("HO_TEN")),
                Phai = reader.GetInt32(reader.GetOrdinal("PHAI")) == 0 ? "Nữ" : "Nam",
                NgaySinh = reader.GetDateTime(reader.GetOrdinal("NGAY_SINH")),
                Cccd = reader.GetString(reader.GetOrdinal("CCCD")),
                QueQuan = reader.IsDBNull(reader.GetOrdinal("QUE_QUAN")) ? null : reader.GetString(reader.GetOrdinal("QUE_QUAN")),
                SoDt = reader.IsDBNull(reader.GetOrdinal("SO_DT")) ? null : reader.GetString(reader.GetOrdinal("SO_DT")),
                VaiTro = reader.GetInt32(reader.GetOrdinal("VAI_TRO")) switch
                {
                    0 => "Điều phối viên",
                    1 => "Bác sĩ",
                    2 => "Kỹ thuật viên",
                    _ => "Unknown"
                },
                ChuyenKhoa = reader.IsDBNull(reader.GetOrdinal("CHUYEN_KHOA")) ? null : reader.GetString(reader.GetOrdinal("CHUYEN_KHOA")),
            };
        }
    }
}
