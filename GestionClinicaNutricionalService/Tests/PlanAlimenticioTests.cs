using System;
using System.Threading;
using System.Threading.Tasks;
using FakeItEasy;
using GestionClinicaNutricional.Application.PlanAlimenticio;
using GestionClinicaNutricional.Domain;
using GestionClinicaNutricional.Domain.Repositories;
using Joseco.DDD.Core.Abstractions;
using Joseco.DDD.Core.Results;
using NUnit.Framework;

namespace Tests
{
	[TestFixture]
	public class PlanAlimenticioTests
	{
		private IPlanAlimenticioRepository planAlimenticioRepository = null!;
		private IPacienteRepository pacienteRepository = null!;
		private IUnitOfWork unitOfWork = null!;

		[SetUp]
		public void Setup()
		{
			planAlimenticioRepository = A.Fake<IPlanAlimenticioRepository>();
			pacienteRepository = A.Fake<IPacienteRepository>();
			unitOfWork = A.Fake<IUnitOfWork>();
		}

		[Test]
		public async Task PlanAlimenticio_ShouldCreatePlanAlimenticioSuccessfully()
		{
			// Arrange
			Paciente paciente = A.Dummy<Paciente>();

			var command = new CreatePlanAlimenticioCommand
			{
				Descripcion = "Plan de prueba",
				Nombre = "Plan Simulado",
				DuracionPlan = DuracionPlan.Mes,
				EstadoPlan = EstadoPlan.Vigente,
				FechaVencimiento = DateTime.Now.AddDays(30),
				PlanComidas = [],
				PacienteId = Guid.NewGuid()
			};

			_ = A.CallTo(() => pacienteRepository.GetByIdAsync(A<Guid>._, A<bool>._))
				.Returns(paciente);

			var handler = new CreatePlanAlimenticioHandler(
				planAlimenticioRepository,
				pacienteRepository,
				unitOfWork);

			// Act
			Result<Guid> result = await handler.Handle(command, CancellationToken.None);

			// Assert
			_ = A.CallTo(() => planAlimenticioRepository.AddAsync(
					A<PlanAlimenticio>.That.Matches(p =>
						p.Descripcion == command.Descripcion &&
						p.Nombre == command.Nombre &&
						p.PacienteId == paciente.Id)))
				.MustHaveHappenedOnceExactly();

			_ = A.CallTo(() => unitOfWork.CommitAsync(A<CancellationToken>._))
				.MustHaveHappenedOnceExactly();

			Assert.That(result.IsSuccess, Is.True);
		}
	}
}
