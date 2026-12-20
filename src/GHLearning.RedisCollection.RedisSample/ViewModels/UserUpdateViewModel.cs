using System.ComponentModel.DataAnnotations;

namespace GHLearning.RedisCollection.RedisSample.ViewModels;

public record UserUpdateViewModel
{
	[Required]
	public string Name { get; init; } = default!;
}
