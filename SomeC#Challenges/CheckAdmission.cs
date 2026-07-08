using System;
using System.Collections.Generic;
using System.Text;

namespace SomeC_Challenges
{
    internal class CheckAdmission
    {

         public string checkAdmission(int age, bool hasInvite)
        {
            if (age >= 18 && hasInvite)
            {
                return "Welcome! Enjoy the event.";
            }
            else if (age >= 18 && !hasInvite)
            {
                return "Access Denied: Missing invitation.";
            }
            else
            {
                return "Access Denied: Too young.";
            }
        }
    }
}
