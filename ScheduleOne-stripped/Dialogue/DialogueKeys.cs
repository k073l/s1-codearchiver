namespace ScheduleOne.Dialogue;
public static class DialogueKeys
{
    public static class Greeting
    {
        public const string GenericGreeting;
        public const string MorningGreeting;
        public const string AfternoonGreeting;
        public const string NightGreeting;
        public const string RainyGreeting;
        public static readonly string[] All;
    }

    public static class Reaction
    {
        public const string HitByCar;
        public const string Hurt;
        public const string NoticedPickpocket;
        public static readonly string[] All;
    }

    public static class Responses
    {
        public const string Agree;
        public const string Decline;
        public const string Gratitude;
        public const string Annoyed;
        public const string Disappointed;
        public const string NegativeExclamation;
        public static readonly string[] All;
    }

    public static class Customer
    {
        public const string RequestDeal;
        public const string RejectCounterOffer;
        public const string AcceptCounterOffer;
        public const string DealRequestExpired;
        public const string ConfirmDeal;
        public const string SampleOfferRejectedCallPolice;
        public const string SuccessfulSample;
        public const string UnsuccessfulSample;
        public const string AwaitingDeal;
        public const string AwaitingDealImpatient;
        public const string DealCompleted;
        public const string DealRejected;
        public const string PostDealRecommendDealer;
        public const string PostDealRecommendSupplier;
        public const string RequestProductInitial;
        public const string RequestProductFollowup;
        public static readonly string[] All;
    }

    public static class Dealer
    {
        public const string Greeting;
        public const string InventoryDepleted;
        public const string FullyDefendedAgainstRobbery;
        public const string PartiallyDefendedAgainstRobbery;
        public const string FailedToDefendAgainstRobbery;
        public const string NotifyPlayerOfRivalDealer;
        public const string ThanksBoss;
        public const string CashReadyToCollect;
        public static readonly string[] All;
    }

    public static class Supplier
    {
        public const string Unlocked;
        public const string DeadDropRequested;
        public const string DeadDropReady;
        public const string RequestRepayment;
        public const string MeetingsUnlocked;
        public const string AgreeToMeeting;
        public const string MeetingGreeting;
        public const string DeliveriesUnlocked;
        public const string RepaymentExplanation;
        public const string ReceivedRepayment;
        public const string DebtCleared;
        public const string DebtReduced;
        public static readonly string[] All;
    }

    public static class Police
    {
        public const string BeginBodySearch;
        public const string BodySearchClear;
        public const string Arrest;
        public const string SearchVehicle;
        public static readonly string[] All;
    }

    public static class SpecialCustomer
    {
        public const string DealCompleted;
        public static readonly string[] All;
    }

    public static class CartelGoon
    {
        public const string StartAmbush;
        public static readonly string[] All;
    }

    public static class Employee
    {
        public const string Greeting;
        public const string NoLocker;
        public const string NoLockerFix;
        public const string ShiftOver;
        public const string Unpaid;
        public const string UnpaidFix;
        public const string NoTasksAssigned;
        public const string NoTasksAssignedFix;
        public const string NothingToDo;
        public const string AssignStashAndProvideItem;
        public const string PutItemInStash;
        public const string BotanistNoSoil;
        public const string BotanistNoSoilFix;
        public const string BotanistNoSeeds;
        public const string BotanistNoSeedsFix;
        public const string BotanistNoShroomSpawn;
        public const string BotanistNoShroomSpawnFix;
        public const string EntityReadyForHarvestButNoDestination;
        public const string EntityReadyForHarvestButNoDestinationFix;
        public const string ConfirmTransfer;
        public static readonly string[] All;
    }
}