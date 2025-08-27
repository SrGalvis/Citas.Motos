using System.ComponentModel.DataAnnotations;

namespace Citas.Shared.Entites;

public class TiposDocumentos
{
    public int Id { get; set; }

    [Display(Name = "Tipo Documento")]
    [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string Name { get; set; } = null!;
}