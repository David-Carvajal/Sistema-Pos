using SistemaPos.Entidades;

namespace SistemaPos.DTO
{
    public class ClienteDTO
    {
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; }
        public int IdTipoIdentificacion { get; set; }
        public string NumeroIdentificacion { get; set; }
        public string CorreoElectronico { get; set; }
        public string TelefonoCliente { get; set; }
        public int IdUsuario { get; set; }


        /// <summary>
        /// Este metodo ClienteDTO crea una instancia de cliente a ClienteDTO
        /// </summary>
        /// <param name="cliente"></param>
        /// <returns>Retorna un ClienteDTO</returns>
        public static ClienteDTO ToDTO(Cliente cliente)
        {
            return new ClienteDTO
            {
                IdCliente = cliente.IdCliente,
                NombreCliente = cliente.NombreCliente,
                IdTipoIdentificacion = cliente.TipoIdentificacion.IdTipoIdentificacion,
                NumeroIdentificacion = cliente.NumeroIdentificacion,
                CorreoElectronico = cliente.CorreoElectronico,
                TelefonoCliente = cliente.TelefonoCliente,
                IdUsuario = cliente.Usuario.IdUsuario
            };
        }


        /// <summary>
        /// Este metodo ToEntity lo que realiza es una instancia de clienteDTO a una instancia cliente 
        /// </summary>
        /// <param name="clienteDTO"></param>
        /// <returns>Retorna un objeto cliente</returns>
        public static Cliente ToEntity(ClienteDTO clienteDTO)
        {
            return new Cliente
            {
                IdCliente = clienteDTO.IdCliente,
                NombreCliente = clienteDTO.NombreCliente,
                NumeroIdentificacion = clienteDTO.NumeroIdentificacion,
                CorreoElectronico = clienteDTO.CorreoElectronico,
                TelefonoCliente = clienteDTO.TelefonoCliente,
                TipoIdentificacion = new TipoIdentificacion { IdTipoIdentificacion = clienteDTO.IdTipoIdentificacion },
                Usuario = new Usuario { IdUsuario = clienteDTO.IdUsuario }

            };
        }
    } 
}
