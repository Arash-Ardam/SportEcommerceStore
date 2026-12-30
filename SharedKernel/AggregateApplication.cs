namespace SharedKernel
{
	public abstract class AggregateApplication
	{

	}

	public static class ApplicationExecutor
	{
		public static async Task<AggregateApplicationResult<TResponse>>
			ExecuteAsync<TResponse>(
				Func<CancellationToken, Task<AggregateApplicationResult<TResponse>>> action,
				Func<DomainException, AggregateApplicationResult<TResponse>>? mapDomainError = null,
				CancellationToken cancellationToken = default)
		{
			try
			{
				return await action(cancellationToken);
			}
			catch (OperationCanceledException)
				when (cancellationToken.IsCancellationRequested)
			{
				throw;
			}
			catch (DomainException exception)
			{
				if(mapDomainError is not null)
					return mapDomainError(exception);

				return AggregateApplicationResult<TResponse>.ToException(exception.Message);

				// TODO: Add Audit Log
			}
			catch (Exception ex)
			{
				return AggregateApplicationResult<TResponse>.ToException(ex.Message);

				// TODO : Log instead
			}
		}

		public static async Task<AggregateApplicationResult>
			ExecuteAsync(
				Func<CancellationToken, Task<AggregateApplicationResult>> action,
				Func<DomainException, AggregateApplicationResult> mapDomainError,
				CancellationToken cancellationToken)
		{
			try
			{
				return await action(cancellationToken);
			}
			catch (OperationCanceledException)
				when (cancellationToken.IsCancellationRequested)
			{
				throw;
			}
			catch (DomainException exception)
			{
				return mapDomainError(exception);
			}
			catch (Exception ex)
			{
				return AggregateApplicationResult.ToException(ex.Message);
			}
		}
	}


	public sealed record AggregateApplicationResult(bool IsSuccess, string? Message, string? ErrorCode, string? ErrorMessage, AggregateApplicationStatus Status)
	{
		public static AggregateApplicationResult ToSuccess(string message)
			=> new AggregateApplicationResult(true, message.Trim(), null, null, AggregateApplicationStatus.Success);
		public static AggregateApplicationResult ToNotFound(string errorCode, string errorMessage)
			=> new AggregateApplicationResult(false, null, errorCode.Trim(), errorMessage.Trim(), AggregateApplicationStatus.NotFound);
		public static AggregateApplicationResult ToValidationError(string errorCode, string errorMessage)
			=> new AggregateApplicationResult(false, null, errorCode.Trim(), errorMessage.Trim(), AggregateApplicationStatus.ValidationError);
		public static AggregateApplicationResult ToInvariantError(string errorCode, string errorMessage)
			=> new AggregateApplicationResult(false, null, errorCode.Trim(), errorMessage.Trim(), AggregateApplicationStatus.Invariant);
		public static AggregateApplicationResult ToException(string errorMessage)
			=> new AggregateApplicationResult(false, null, "SystemError", errorMessage.Trim(), AggregateApplicationStatus.Exception);
	}

	public sealed record AggregateApplicationResult<T>(bool IsSuccess, string? Message, string? ErrorCode, string? ErrorMessage, T? Result, AggregateApplicationStatus Status)
	{
		public static AggregateApplicationResult<T> ToSuccess(T data, string message)
			=> new AggregateApplicationResult<T>(true, message.Trim(), null, null, data, AggregateApplicationStatus.Success);
		public static AggregateApplicationResult<T> ToNotFound(string errorCode, string errorMessage)
			=> new AggregateApplicationResult<T>(false, null, errorCode.Trim(), errorMessage.Trim(), default, AggregateApplicationStatus.NotFound);
		public static AggregateApplicationResult<T> ToValidationError(string errorCode, string errorMessage)
			=> new AggregateApplicationResult<T>(false, null, errorCode.Trim(), errorMessage.Trim(), default, AggregateApplicationStatus.ValidationError);
		public static AggregateApplicationResult<T> ToInvariantError(string errorCode, string errorMessage)
			=> new AggregateApplicationResult<T>(false, null, errorCode.Trim(), errorMessage.Trim(), default, AggregateApplicationStatus.Invariant);
		public static AggregateApplicationResult<T> ToException(string errorMessage)
			=> new AggregateApplicationResult<T>(false, null, "SystemError", errorMessage.Trim(), default, AggregateApplicationStatus.Exception);
	}

	public enum AggregateApplicationStatus
	{
		Success = 1,
		NotFound = 2,
		ValidationError = 3,
		Invariant = 4,
		Exception = 5
	}


}
