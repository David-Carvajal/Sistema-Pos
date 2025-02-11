using SistemaPos.ConexionBaseDatos;
using SistemaPos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPos.Repositorios
{
    public class RepositorioTipoIdentificacion : RepositorioBase
    {
        public RepositorioTipoIdentificacion()
        {
        }

        public List<TipoIdentificacion> Consultar()
        {
            var reader = conexion.EjecutarConsultaSql("SELECT IdTipoIdentificacion, NombreTipoIdentificacion, Siglas FROM TipoIdentificacion;");

            List<TipoIdentificacion> listaTipoIdentificacion = new List<TipoIdentificacion>();

            while (reader.Read())
            {
                TipoIdentificacion TipoIdentificacion = new TipoIdentificacion(reader);
                listaTipoIdentificacion.Add(TipoIdentificacion);
            }

            reader.Close();

            return listaTipoIdentificacion;
        }
        public int Insertar(TipoIdentificacion registro)
        {
            return conexion.EjecutarComandoSql($"INSERT INTO TipoIdentificacion (NombreTipoIdentificacion,Siglas) Values('{registro.NombreTipoIdentificacion}','{registro.Siglas}')");
        }

        public int Modificar(TipoIdentificacion registro)
        {
            return conexion.EjecutarComandoSql($"UPDATE TipoIdentificacion SET NombreTipoIdentificacion='{registro.NombreTipoIdentificacion}',Siglas='{registro.Siglas}' WHERE IdTipoIdentificacion = {registro.IdTipoIdentificacion}");
        }

        public int Eliminar(TipoIdentificacion registro)
        {
            return conexion.EjecutarComandoSql($"DELETE FROM TipoIdentificacion WHERE IdTipoIdentificacion = {registro.IdTipoIdentificacion}");
        }
    }
}
