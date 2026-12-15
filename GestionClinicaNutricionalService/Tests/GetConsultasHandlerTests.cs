using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FakeItEasy;
using GestionClinicaNutricional.Application.Paciente;
using GestionClinicaNutricional.Domain;
using GestionClinicaNutricional.Domain.Repositories;
using Joseco.DDD.Core.Results;
using NUnit.Framework;

namespace Tests
{
	[TestFixture]
	public class GetConsultasHandlerTests
	{
		private IConsultaInicialRepository consultaInicialRepository = null!;

		[SetUp]
		public void Setup()
		{
			consultaInicialRepository = A.Fake<IConsultaInicialRepository>();
		}

		[Test]
		public async Task GetConsultas_ShouldReturnConsultasForPaciente()
		{
			// Arrange
			var pacienteId = Guid.NewGuid();
			var consultas = new List<ConsultaInicial>
			{
				A.Dummy<ConsultaInicial>(),
				A.Dummy<ConsultaInicial>()
			};

			var command = new GetConsultasCommand { PacienteId = pacienteId };

			_ = A.CallTo(() => consultaInicialRepository.AllConsultasAsync(pacienteId))
				.Returns(consultas);

			var handler = new GetConsultasHandler(consultaInicialRepository);

			// Act
			Result<List<ConsultaInicial>> result = await handler.Handle(command, CancellationToken.None);

			// Assert
			_ = A.CallTo(() => consultaInicialRepository.AllConsultasAsync(pacienteId))
				.MustHaveHappenedOnceExactly();

			Assert.That(result.IsSuccess, Is.True);
			Assert.That(result.Value, Is.EqualTo(consultas));
		}
	}
}
