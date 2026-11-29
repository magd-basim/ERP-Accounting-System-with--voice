USE [SALES_DB12]
GO

/****** Object:  StoredProcedure [dbo].[SP_SEARCH_AUDIT_LOG]    Script Date: 20/02/48 10:18:56 م ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE     PROCEDURE [dbo].[SP_SEARCH_AUDIT_LOG]
    @FromDate       DATETIME        = NULL,
    @ToDate         DATETIME        = NULL,
    @UserID         INT             = NULL,
    @ActionType     NVARCHAR(50)    = NULL,
    @ScreenName     NVARCHAR(100)   = NULL,
    @ModuleName     NVARCHAR(50)    = NULL,
    @RecordID       BIGINT          = NULL,
	@Status NVARCHAR(20) = NULL,
@Severity NVARCHAR(20) = NULL,
	 @QuickSearch    NVARCHAR(200)   = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        LOG_ID, USER_ID, USER_NAME, ACTION_TYPE, SCREEN_NAME, MODULE_NAME,
        TABLE_NAME, RECORD_ID, DESCRIPTION, OLD_VALUE, NEW_VALUE,
        MACHINE_NAME, IP_ADDRESS, ACTION_DATE, SESSION_ID
    FROM TBL_AUDIT_LOG
    WHERE
        (@FromDate   IS NULL OR ACTION_DATE >= @FromDate)
        AND (@ToDate     IS NULL OR ACTION_DATE <  DATEADD(DAY, 1, @ToDate))
        AND (@UserID     IS NULL OR USER_ID     = @UserID)
        AND (@ActionType IS NULL OR ACTION_TYPE = @ActionType)
        AND (@ScreenName IS NULL OR SCREEN_NAME = @ScreenName)
        AND (@ModuleName IS NULL OR MODULE_NAME = @ModuleName)
        AND (@RecordID   IS NULL OR RECORD_ID   = @RecordID)
		AND (@Status IS NULL OR STATUS = @Status)
AND (@Severity IS NULL OR SEVERITY = @Severity)
		AND (
    @QuickSearch IS NULL
    OR USER_NAME LIKE '%' + @QuickSearch + '%'
    OR DESCRIPTION LIKE '%' + @QuickSearch + '%'
    OR SCREEN_NAME LIKE '%' + @QuickSearch + '%'
    OR MODULE_NAME LIKE '%' + @QuickSearch + '%'
    OR CAST(LOG_ID AS NVARCHAR(20)) = @QuickSearch
)
    ORDER BY ACTION_DATE DESC;
END
GO

