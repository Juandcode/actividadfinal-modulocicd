using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Joseco.DDD.Core.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GestionClinicaNutricional.Domain
{
	public class PlanComida : Entity
	{
		[JsonIgnore]
		[Key]
		public new Guid Id { get; set; }
		public string Nombre { get; set; } = null!;
		public string Descripcion { get; set; } = null!;
		public CategoriaComida Categoria { get; init; }

		[JsonIgnore]
		public Guid PlanAlimenticioId { get; set; }
		[JsonIgnore]
		[ValidateNever]
		public virtual PlanAlimenticio PlanAlimenticio { get; set; } = null!;
	}
}
