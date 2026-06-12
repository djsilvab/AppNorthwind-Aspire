create procedure dbo.spTickets_Insert
    @Title nvarchar(50),
    @Description nvarchar(max),
    @Priority int = 5
as
begin
    insert into dbo.Tickets(Title, [Description], Priority)
    values(@Title,@Description,@Priority);
end

GO

