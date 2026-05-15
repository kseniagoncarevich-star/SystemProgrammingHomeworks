using System;
using System.Collections.Generic;
using System.Text;

namespace Homework4
{
    public class SumCalculator
    {
        public Task<long> CalculateSumAsync(int start, int end, IProgress<long> progress, CancellationToken token)
        {
            var tcs = new TaskCompletionSource<long>();
            long totalSum = 0;
            long evenCount = 0;

            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    for (int i = start; i <= end; i++)
                    {
                        token.ThrowIfCancellationRequested();

                        if (i % 2 == 0)
                        {
                            totalSum += i;
                            evenCount++;
                            
                            if (i % 100 == 0 || i == end)
                            {
                                progress.Report(evenCount);
                            }
                        }
                    }
                    tcs.SetResult(totalSum);
                }
                catch (OperationCanceledException)
                {
                    tcs.SetCanceled();
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });

            return tcs.Task;
        }

    }
}
