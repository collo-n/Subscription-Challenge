using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subscription_Challenge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Complete a challenge activity to apply business rule
            Challenge: Improve renewal rate of subscriptions
            You've been asked to add a feature to your company's software. 
            The feature is intended to improve the renewal rate of subscriptions 
            to the software. Your task is to display a renewal message when a user 
            logs into the software system and is notified their subscription will 
            soon end. You'll need to add a couple of decision statements to properly 
            add branching logic to the application to satisfy the requirements.
             */

            Random random = new Random();
            int dayUntilExpiration = random.Next(12);
            int discountPercentage = 0;

            if (dayUntilExpiration <= 5)
            {
                discountPercentage = 10;
            }
            if (dayUntilExpiration == 1)
            {
                discountPercentage = 20;
            }

            if (dayUntilExpiration <= 10)
            {
                if (dayUntilExpiration <= 5)
                {
                    if (dayUntilExpiration == 0)  // Check 0 first
                    {
                        Console.WriteLine("Your subscription has expired.");
                    }
                    else if (dayUntilExpiration == 1)  // Then check 1
                    {
                        Console.WriteLine($"Your subscription expires in {dayUntilExpiration} day.\nRenew now and save {discountPercentage}%.");
                    }
                    else
                    {
                        Console.WriteLine($"Your subscription expires in {dayUntilExpiration} days.\nRenew now and save {discountPercentage}%.");
                    }
                }
                else
                {
                    Console.WriteLine($"Your subscription expires in {dayUntilExpiration} days! Renew now!");
                }
            }

            /*
            Other possible solution:
            
            if (daysUntilExpiration == 0)
            {
                Console.WriteLine("Your subscription has expired.");
            }
            else if (daysUntilExpiration == 1)
            {
                Console.WriteLine("Your subscription expires within a day!");
                discountPercentage = 20;
            }
            else if (daysUntilExpiration <= 5)
            {
                Console.WriteLine($"Your subscription expires in {daysUntilExpiration} days.");
                discountPercentage = 10;
            }
            else if (daysUntilExpiration <= 10)
            {
                Console.WriteLine("Your subscription will expire soon. Renew now!");
            }

            if (discountPercentage > 0)
            {
                Console.WriteLine($"Renew now and save {discountPercentage}%.");
            }

             */
        }
    }
}
