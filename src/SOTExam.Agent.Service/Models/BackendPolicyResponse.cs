namespace SOTExam.Agent.Service.Models;

public sealed record BackendPolicyResponse(
    string PolicyVersion,
    PolicySettings Policy);
