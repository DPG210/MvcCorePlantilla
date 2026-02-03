using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using MvcCorePlantilla.Models;
using System.Data;
using System.Data.Common;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

#region VISTAS
//create view V_ALL_DATOS
//AS
//	SELECT 
//        U.idusuario,
//        U.Nombre,
//        U.APELLIDOS,
//        U.EMAIL,
//        U.IMAGEN,
//        A.NOMBRE AS NOMBRE_ACTIVIDAD,
//        I.QUIERE_SER_CAPITAN,
//        I.FECHA_INSCRIPCION,
//        C.NOMBRE AS NOMBRE_CURSO 
//    FROM USUARIOSTAJAMAR U 
//    INNER JOIN INSCRIPCIONES I ON U.IDUSUARIO = I.ID_USUARIO 
//    INNER JOIN EVENTO_ACTIVIDADES E ON I.IDEVENTOACTIVIDAD = E.IDACTIVIDAD
//    INNER JOIN ACTIVIDADES A ON E.IDACTIVIDAD = A.ID_ACTIVIDAD
//    INNER JOIN CURSOSTAJAMAR C ON U.IDCURSO = C.IDCURSO
//GO
#endregion

namespace MvcCorePlantilla.Repositories
{
    public class RepositoryAlumnos
    {
        DataTable tableAlumnos;
        DataTable tableDatos;
        public RepositoryAlumnos()
        {
            
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=COSASMARTES;Persist Security Info=True;User ID=SA;Password=Admin123;Encrypt=True;Trust Server Certificate=True";
            string sql = "select * from V_ALL_DATOS";
            SqlDataAdapter ad = new SqlDataAdapter( sql,connectionString);
            this.tableAlumnos = new DataTable();
            ad.Fill(this.tableAlumnos);
            string sql2 = "select * from usuariostajamar";
            SqlDataAdapter ad2= new SqlDataAdapter( sql2,connectionString);
            this.tableDatos = new DataTable();
            ad2.Fill(this.tableDatos);
        }

        public List<Alumno> GetAlumnos()
        {
            var consulta = from datos in this.tableDatos.AsEnumerable() select datos;

            List<Alumno> alumnos = new List<Alumno>();
            foreach(var row in consulta)
            {
                Alumno alum = new Alumno
                {
                    IdUsuario = row.Field<int>("Idusuario"),
                    Nombre = row.Field<string>("nombre"),
                    Apellidos = row.Field<string>("apellidos"),
                    Email = row.Field<string>("email"),
                    Imagen = row.Field<string>("imagen"),
                    IdCurso = row.Field<int>("idcurso")
                };
                alumnos.Add(alum);
            }
            return alumnos;
        }
        public AlumnoDatos FindAlumno(int idAlumno)
        {
            var consulta = from datos in this.tableAlumnos.AsEnumerable() where datos.Field<int>("idusuario") == idAlumno select datos;
            var row = consulta.First();
            Alumno alum = new Alumno();
            alum.IdUsuario = row.Field<int>("Idusuario");
            alum.Nombre = row.Field<string>("nombre");
            alum.Apellidos = row.Field<string>("apellidos");
            alum.Email = row.Field<string>("email");
            alum.Imagen = row.Field<string>("imagen");
            alum.IdCurso = 0;
            string acti = row.Field<string>("nombre_Actividad");
            bool cap = row.Field<bool>("quiere_ser_capitan");
            DateTime fech = row.Field<DateTime>("fecha_inscripcion");
            string mas = row.Field<string>("nombre_curso");

            AlumnoDatos model = new AlumnoDatos();
            model.Alum = alum;
            model.Actividad = acti;
            model.Capitan = cap;
            model.Fecha = fech;
            model.Master = mas;

            return model;
        }
    }
}
