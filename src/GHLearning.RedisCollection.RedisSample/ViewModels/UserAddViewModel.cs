using System.ComponentModel.DataAnnotations;

namespace GHLearning.RedisCollection.RedisSample.ViewModels;

public record UserAddViewModel
{
	[Required]
	public string Account { get; init; } = default!;
	[Required]
	public string Name { get; init; } = default!;
}
