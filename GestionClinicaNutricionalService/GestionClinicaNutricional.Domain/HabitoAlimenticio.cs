using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Joseco.DDD.Core.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GestionClinicaNutricional.Domain
{
	public class HabitoAlimenticio : Entity
	{
		[Key]
		public new Guid Id { get; set; }
		public string Nombre { get; set; } = null!;
		public string Descripcion { get; set; } = null!;

		public CategoriaComida Categoria { get; init; }
		//public TipoComida TipoComida { get; set; }

		[JsonIgnore]
		[ValidateNever]
		public ConsultaInicial ConsultaInicial { get; set; } = null!;
		[JsonIgnore]
		public Guid ConsultaInicialId { get; set; }
	}
}
