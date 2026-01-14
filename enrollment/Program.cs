// See https://aka.ms/new-console-template for more information//
//Console.WriteLine("Hello, World!");
using System;   
using System.Collections.Generic;
using System.Collections.Concurrent;
// I want to process enrollment request in the order recieved using queue<enrollmentrequest>
// want to undo the last acton performed using stack<enrollmentrequest>
//want to see training sessions sorted chronologically using sortedset<datetime,session>
//I want to safely manage enrollment when multiple users enroll simultaneously using concurrentDictionary<int,enrollmentrequest>
class EnrollmentRequest
{
    public int RequestId { get; set; }
    public string UserName { get; set; }
    public DateTime RequestDate { get; set; }
    public EnrollmentRequest(int requestId, string userName)
    {
        RequestId = requestId;
        UserName = userName;
        RequestDate = DateTime.Now;
    }
}   
class Program
{
    static void Main(string[] args)
    {
        // Queue for processing enrollment requests in order
        Queue<EnrollmentRequest> enrollmentQueue = new Queue<EnrollmentRequest>();
        enrollmentQueue.Enqueue(new EnrollmentRequest(1, "Chinna"));
        enrollmentQueue.Enqueue(new EnrollmentRequest(2, "Chinni"));
        while (enrollmentQueue.Count > 0)
        {
            EnrollmentRequest request = enrollmentQueue.Dequeue();
            Console.WriteLine($"Processing enrollment request {request.RequestId} for {request.UserName}");
        }
        // Stack for undoing the last action
        Stack<EnrollmentRequest> actionStack = new Stack<EnrollmentRequest>();
        actionStack.Push(new EnrollmentRequest(3, "Nani"));
        actionStack.Push(new EnrollmentRequest(4, "Rewa"));
        if (actionStack.Count > 0)
        {
            EnrollmentRequest lastAction = actionStack.Pop();
            Console.WriteLine($"Undoing last action for request {lastAction.RequestId} of {lastAction.UserName}");
        }
        // SortedSet for training sessions sorted chronologically
        SortedSet<DateTime> trainingSessions = new SortedSet<DateTime>();
        trainingSessions.Add(new DateTime(2026, 5, 1));
        trainingSessions.Add(new DateTime(2026, 4, 15));
        trainingSessions.Add(new DateTime(2026, 6, 10));
        Console.WriteLine("Training sessions in chronological order:");
        foreach (var session in trainingSessions)
        {
            Console.WriteLine(session.ToShortDateString());
        }
        // ConcurrentDictionary for managing enrollments safely
        ConcurrentDictionary<int, EnrollmentRequest> enrollmentDict = new ConcurrentDictionary<int, EnrollmentRequest>();
        enrollmentDict.TryAdd(5, new EnrollmentRequest(5, "Eve"));
        enrollmentDict.TryAdd(6, new EnrollmentRequest(6, "Frank"));
        foreach (var kvp in enrollmentDict)
        {
            Console.WriteLine($"Enrollment request {kvp.Key} for {kvp.Value.UserName}");
        }
    }
}   