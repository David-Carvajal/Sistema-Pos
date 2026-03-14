using SistemaPos.Repositorios;
using SistemaPos.ConexionBaseDatos;
using SistemaPos.Entidades;

namespace SistemaPos.Repositorios
{
    public class RepositorioCargo : RepositorioBase
    {
        public RepositorioCargo()
        {
                
        }

        public List<Cargo> Consultar()
        {
            var reader = conexion.EjecutarConsultaSql("SELECT IdCargo, NombreTipoCargo FROM Cargo;");

            List<Cargo> listaCargo = new List<Cargo>();

            while (reader.Read())
            {
                Cargo cargo = new Cargo(reader);
                listaCargo.Add(cargo);
            }

            reader.Close();

            return listaCargo;
        }

        public int Insertar(Cargo registro) 
        {
           return conexion.EjecutarComandoSql ($"INSERT INTO Cargo (NombreTipoCargo) Values('{registro.NombreTipoCargo}')");
        }

        public int Modificar(Cargo registro)
        {
            return conexion.EjecutarComandoSql($"UPDATE Cargo SET NombreTipoCargo ='{registro.NombreTipoCargo}' WHERE IdCargo = {registro.IdCargo}");
        }

        public int Eliminar(Cargo registro)
        {
            return conexion.EjecutarComandoSql($"DELETE FROM Cargo WHERE IdCargo = {registro.IdCargo}");
        }
    }
} 