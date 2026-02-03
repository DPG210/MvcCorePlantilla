using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using MvcCorePlantilla.Models;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

#region PROCESOS_ALMACENADO
//create procedure SP_PLANTILLA_UPSERT
//(@numEmpleado int, @codHosp int, @codSala int, @ape nvarchar(50), @fun nvarchar(50), @t nvarchar(50), @sal int)
//as
//begin
//	if exists (select 1 from PLANTILLA where EMPLEADO_NO=@numEmpleado)
//	begin
//		update PLANTILLA set HOSPITAL_COD=@codHosp, SALA_COD = @codSala, APELLIDO = @ape, FUNCION = @fun, T = @t, SALARIO = @sal where EMPLEADO_NO=@numEmpleado
//	end
//	else
//	begin
//		insert into PLANTILLA values(@codHosp, @codSala, @numEmpleado, @ape, @fun, @t, @sal)
//	end
//end
//go
#endregion

namespace MvcCorePlantilla.Repositories
{
    public class RepositoryPlantilla
    {
        private SqlConnection cn;
        private SqlCommand com;
        private DataTable tablePlantilla;
        public RepositoryPlantilla()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITALES;Persist Security Info=True;User ID=SA;Password=Admin123;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
            string sql = "select * from plantilla";
            SqlDataAdapter ad = new SqlDataAdapter(sql,this.cn);
            this.tablePlantilla = new DataTable();
            ad.Fill(this.tablePlantilla);
        }

        public List<Trabajador> GetPlantilla()
        {
            var consulta = from datos in this.tablePlantilla.AsEnumerable() select datos;
            List<Trabajador> plantilla = new List<Trabajador>();
            foreach(var row in consulta)
            {
                Trabajador pl = new Trabajador
                {
                    CodHospital = row.Field<int>("Hospital_cod"),
                    SalaCod = row.Field<int>("sala_cod"),
                    EmpeladoNo = row.Field<int>("empleado_no"),
                    Apellido = row.Field<string>("apellido"),
                    Funcion = row.Field<string>("funcion"),
                    T = row.Field<string>("t"),
                    Salario = row.Field<int>("salario")
                };
                plantilla.Add(pl);
            }
            return plantilla;
        }
        public List<string> GetFunciones()
        {
            var consulta= (from datos in this.tablePlantilla.AsEnumerable()
                          select datos.Field<string>("funcion")).Distinct();
            
            return consulta.ToList();
        }
        public ResumenPlantilla GetPlantillaOficio(string funcion)
        {
            var consulta = from datos in this.tablePlantilla.AsEnumerable()
                           where datos.Field<string>("funcion") == funcion
                           select datos;
            if( consulta.Count() == 0 )
            {
                ResumenPlantilla model = new ResumenPlantilla();
                model.Empleados = 0;
                model.MaxSalario = 0;
                model.MedSalario = 0;
                model.Plantilla = null;
                return model;
            }
            else
            {
                consulta = consulta.OrderBy(z => z.Field<int>("salario"));
                int personas = consulta.Count();
                int max = consulta.Max(x => x.Field<int>("salario"));
                double med = consulta.Average(x => x.Field<int>("salario"));
                List<Trabajador> empleados = new List<Trabajador>();
                foreach( var row in consulta )
                {
                    Trabajador emp = new Trabajador
                    {
                        CodHospital = row.Field<int>("Hospital_cod"),
                        SalaCod = row.Field<int>("sala_cod"),
                        EmpeladoNo = row.Field<int>("empleado_no"),
                        Apellido = row.Field<string>("apellido"),
                        Funcion = row.Field<string>("funcion"),
                        T = row.Field<string>("t"),
                        Salario = row.Field<int>("salario")
                    };
                    empleados.Add(emp);
                }
                ResumenPlantilla model = new ResumenPlantilla();
                model.Plantilla = empleados;
                model.Empleados = personas;
                model.MaxSalario = max;
                model.MedSalario = med;
                return model;
            }
        }
        public async Task InsertPlantilla(int hopCod, int salaCod, int empNo, string ape, string fun, string t, int sal)
        {
            string sql = "SP_PLANTILLA_UPSERT";
            this.com.Parameters.AddWithValue("@numEmpleado", empNo);
            this.com.Parameters.AddWithValue("@codHosp", hopCod);
            this.com.Parameters.AddWithValue("@codSala", salaCod);
            this.com.Parameters.AddWithValue("@ape", ape);
            this.com.Parameters.AddWithValue("@fun", fun);
            this.com.Parameters.AddWithValue("@t", t);
            this.com.Parameters.AddWithValue("@sal", sal);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            
        }
        public async Task DeletePlantilla(int empNo)
        {
            string sql = "delete from plantilla where empleado_no=@empNo";
            this.com.Parameters.AddWithValue("@empNo", empNo);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText += sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
        }

        public Trabajador GetPlantillaDetails(int empNo)
        {
            var consulta = from datos in this.tablePlantilla.AsEnumerable()
                           where datos.Field<int>("empleado_no")== empNo
                           select datos;
            Trabajador empleado= new Trabajador();
            var row = consulta.First();
            empleado.CodHospital = row.Field<int>("Hospital_cod");
            empleado.SalaCod = row.Field<int>("sala_cod");
            empleado.EmpeladoNo = row.Field<int>("empleado_no");
            empleado.Apellido = row.Field<string>("apellido");
            empleado.Funcion = row.Field<string>("funcion");
            empleado.T = row.Field<string>("t");
            empleado.Salario = row.Field<int>("salario");
            return empleado;
        }
    }
}
