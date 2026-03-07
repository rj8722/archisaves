using System;
using System.Collections.Generic;
using System.Text;

namespace ArchiSaves.Core.Tasks;

public class TestTask : WorkerTask
{
    public TestTask() : base("Test", "Work Simulation")
    {
    }

    protected override Step[] Steps =>
    [
        new() { Name = "Generating work", Action = async () => {
            await Task.Delay(TimeSpan.FromSeconds(10));
        }},

        new() { Name = "Implementing tasks", Action = async () => {
            await Task.Delay(TimeSpan.FromSeconds(10));
        }},

        new() { Name = "Cleaning up", Action = async () => {
            await Task.Delay(TimeSpan.FromSeconds(10));
        }}
    ];
}
