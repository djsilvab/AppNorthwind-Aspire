create procedure dbo.spTickets_Update
    @Id int,
    @Title nvarchar(50),
    @Description nvarchar(max),
    @DateCompleted datetime2,
    @Priority int = 5
as
begin
    update dbo.Tickets
    set Title = @Title, 
        [Description] = @Description,
        DateCompleted = @DateCompleted,
        Priority = @Priority
    where Id = @Id;
    
end

GO

