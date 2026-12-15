using Joseco.DDD.Core.Results;
using MediatR;

namespace GestionClinicaNutricional.Application.Paciente
{
	public class CreatePacienteCommand : IRequest<Result<Guid>>
	{
		public string CI { get; init; } = null!;
		public string Nombre { get; init; } = null!;
		public string Apellido { get; init; } = null!;
	}
}
