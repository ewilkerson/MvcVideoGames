
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace MvcVideoGames.Models
{
    public partial class ViewGamePublisher : BaseObject
    {
        #region Properties
        private int _gamePublisherId;
        /// <summary>
        ///GamePublisherId
        /// </summary>
        [ScaffoldColumn(false)]
        [DisplayName("Game Publisher Id")]

        public int GamePublisherId
        {
            get { return _gamePublisherId; }
            set { _gamePublisherId = value; }
        }

        private int _gamePublisherUserInfoStatusID;
        /// <summary>
        ///GamePublisherUserInfoStatusID
        /// </summary>
        [Required(ErrorMessage = "This Game Publisher User Info Status ID is required.")]
        [DisplayName("Game Publisher User Info Status ID")]
        [Range(1, int.MaxValue, ErrorMessage = "Game Publisher User Info Status ID cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public int GamePublisherUserInfoStatusID
        {
            get { return _gamePublisherUserInfoStatusID; }
            set { _gamePublisherUserInfoStatusID = value; }
        }

        private int _gamePublisherUserInfoCompanyID;
        /// <summary>
        ///GamePublisherUserInfoCompanyID
        /// </summary>
        [Required(ErrorMessage = "This Game Publisher User Info Company ID is required.")]
        [DisplayName("Game Publisher User Info Company ID")]
        [Range(1, int.MaxValue, ErrorMessage = "Game Publisher User Info Company ID cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public int GamePublisherUserInfoCompanyID
        {
            get { return _gamePublisherUserInfoCompanyID; }
            set { _gamePublisherUserInfoCompanyID = value; }
        }

        private int _gameId;
        /// <summary>
        ///GameId
        /// </summary>
        [Required(ErrorMessage = "This Game Id is required.")]
        [DisplayName("Game Id")]
        [Range(1, int.MaxValue, ErrorMessage = "Game Id cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public int GameId
        {
            get { return _gameId; }
            set { _gameId = value; }
        }

        private int _publisherId;
        /// <summary>
        ///PublisherId
        /// </summary>
        [Required(ErrorMessage = "This Publisher Id is required.")]
        [DisplayName("Publisher Id")]
        [Range(1, int.MaxValue, ErrorMessage = "Publisher Id cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public int PublisherId
        {
            get { return _publisherId; }
            set { _publisherId = value; }
        }

        private bool _gamePublisherActiveYesNo;
        /// <summary>
        ///GamePublisherActiveYesNo
        /// </summary>
        [Required(ErrorMessage = "This Game Publisher Active Yes No is required.")]
        [DisplayName("Game Publisher Active Yes No")]

        public bool GamePublisherActiveYesNo
        {
            get { return _gamePublisherActiveYesNo; }
            set { _gamePublisherActiveYesNo = value; }
        }

        private string _userInfoCompanyName;
        /// <summary>
        ///UserInfoCompanyName
        /// </summary>

        [DisplayName("User Info Company Name")]
        [DataType(DataType.MultilineText)]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "User Info Company Name cannot be null or empty or only have white space or 200 characters maximum.")]
        public string UserInfoCompanyName
        {
            get { return _userInfoCompanyName; }
            set { _userInfoCompanyName = value; }
        }

        private string _userInfoStatusName;
        /// <summary>
        ///UserInfoStatusName
        /// </summary>

        [DisplayName("User Info Status Name")]
        [DataType(DataType.Text)]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "User Info Status Name cannot be null or empty or only have white space or 50 characters maximum.")]
        public string UserInfoStatusName
        {
            get { return _userInfoStatusName; }
            set { _userInfoStatusName = value; }
        }

        private string _game_name;
        /// <summary>
        ///Game_name
        /// </summary>
        //[Required(ErrorMessage = "This Game name is required.")]
        [DisplayName("Game name")]
        [DataType(DataType.MultilineText)]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Game name cannot be null or empty or only have white space or 200 characters maximum.")]
        public string Game_name
        {
            get { return _game_name; }
            set { _game_name = value; }
        }

        private string _publisher_name;
        /// <summary>
        ///Publisher_name
        /// </summary>
        //[Required(ErrorMessage = "This Publisher name is required.")]
        [DisplayName("Publisher name")]
        [DataType(DataType.MultilineText)]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Publisher name cannot be null or empty or only have white space or 100 characters maximum.")]
        public string Publisher_name
        {
            get { return _publisher_name; }
            set { _publisher_name = value; }
        }

        #endregion

        #region Constants

        #endregion

        #region Instance Methods
        public ViewGamePublisher() : base()
        {
            _gamePublisherId = 0;
            _gamePublisherUserInfoStatusID = 0;
            _gamePublisherUserInfoCompanyID = 0;
            _gameId = 0;
            _publisherId = 0;
            _gamePublisherActiveYesNo = false;
            _userInfoCompanyName = string.Empty;
            _userInfoStatusName = string.Empty;

        }
        #endregion

    }
}
