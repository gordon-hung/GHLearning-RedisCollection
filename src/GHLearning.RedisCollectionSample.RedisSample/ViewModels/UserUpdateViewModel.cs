using System.ComponentModel.DataAnnotations;

namespace GHLearning.RedisCollectionSample.RedisSample.ViewModels;

public record UserUpdateViewModel
{
	[Required]
	public string Name { get; init; } = default!;
}
