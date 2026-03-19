using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CasosUso.DTOs;
using CasosUso.InterfacesCU;
using ExcepcionesPropias.Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;

namespace LogicaAplicacion.CasosUso
{
    public class CUAltaPago : IAltaPago
    {
        public IRepositorio<Pago> _repoPagos;
        public IRepositorio<TipoGasto> _repoTipoGastos;

        public CUAltaPago(IRepositorio<Pago> repoPagos, IRepositorio<TipoGasto> repoTipoGastos)
        {
            _repoPagos = repoPagos;
            _repoTipoGastos = repoTipoGastos;
        }

        public void EjecutarAltaPago(PagoDTO dto, Usuario usuarioActual)
        {
            if (dto == null) throw new DatosInvalidosException("No se recibieron datos para registrar el pago");

            TipoGasto tipoGasto = _repoTipoGastos.FindById(dto.TipoGastoId);

            if (tipoGasto == null) throw new OperacionInvalidaException("El tipo de gasto indicado no existe");

            if (usuarioActual == null) throw new OperacionInvalidaException("Usuario invalido");

            Pago nuevo = MapperPagos.ToPago(dto, tipoGasto);

            nuevo.Usuario = usuarioActual;
            nuevo.Validar();
            _repoPagos.Add(nuevo);
        }

        }
    }
   


