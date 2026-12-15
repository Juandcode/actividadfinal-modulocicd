using GestionClinicaNutricional.Domain;
using GestionClinicaNutricional.Domain.Repositories;
using Joseco.DDD.Core.Results;
using MediatR;

namespace GestionClinicaNutricional.Application.Paciente
{
	public class GetConsultasHandler(IConsultaInicialRepository consultaInicialRepository)
		: IRequestHandler<GetConsultasCommand, Result<List<ConsultaInicial>>>
	{
		public async Task<Result<List<ConsultaInicial>>> Handle(GetConsultasCommand request, CancellationToken cancellationToken)
		{
			List<ConsultaInicial> consultas = await consultaInicialRepository.AllConsultasAsync(request.PacienteId);
			return consultas;
		}
	}
}
