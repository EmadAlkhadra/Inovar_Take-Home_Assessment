namespace Inovar_Assessment.Domain.Exceptions;

public class OpportunityNotFoundException : Exception
{
    public OpportunityNotFoundException(int id)
        : base($"Opportunity {id} was not found.")
    {
    }
}

public class InvalidOpportunityStateException : Exception
{
    public InvalidOpportunityStateException(string message)
        : base(message)
    {
    }
}
