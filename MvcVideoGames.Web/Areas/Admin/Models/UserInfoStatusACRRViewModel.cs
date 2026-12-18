
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using MvcVideoGames.Models;

    namespace MvcVideoGames.Web.Areas.Admin.Models
    {
    public class UserInfoStatusACRRViewModel
    {

    private int _userInfoStatusACRRID;
    /// <summary>
    ///UserInfoID
    /// </summary>
    [ScaffoldColumn(false)]
    [DisplayName("UserInfo StatusACRR ID")]
    public int UserInfoStatusACRRID
    {
    get { return _userInfoStatusACRRID; }
    set { _userInfoStatusACRRID = value; }
    }

    private EnumUserInfoStatusACRR enumUserInfoStatusACRR;

    [DisplayName("User Info Status ACRR Enum")]
    public EnumUserInfoStatusACRR UserInfoStatusACRREnum
    {
    get { return enumUserInfoStatusACRR; }
    set { enumUserInfoStatusACRR = value; }
    }

    private string _noteMessage;
    /// <summary>
    ///Note Message
    /// </summary>
    [DisplayName("Note Message")]
    [DataType(DataType.MultilineText)]
    [StringLength(4000, MinimumLength = 1, ErrorMessage = "Message cannot be null or empty or only have white space or 4000 characters maximum.")]
    public string NoteMessage
    {
    get { return _noteMessage; }
    set { _noteMessage = value; }
    }

    }
    }
  