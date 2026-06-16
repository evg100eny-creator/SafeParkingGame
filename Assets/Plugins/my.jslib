mergeInto(LibraryManager.library, {

  SetToLeaderboard: function(value) {
    if (window.ysdk) {
      window.ysdk.getLeaderboards().then(lb => {
        lb.setLeaderboardScore("MaxLevel", value)
        .then(() => {
          console.log("Score submitted successfully");
        })
        .catch(err => {
          console.error("Error submitting score", err);
        });
      });
    } else {
      console.error('Yandex SDK не инициализирован');
    }
  },

  ShowAdvNextLevel : function() {
    ysdk.adv.showFullscreenAdv({
      callbacks: {
        onClose: function(wasShown) {
          SendMessage("GameManager", "NextLevelBtn");
        },
        onError: function(error) {
          // some action on error
        }
      }
    })
  },

  ShowAdvRestartLevel : function() {
    ysdk.adv.showFullscreenAdv({
      callbacks: {
        onClose: function(wasShown) {
          SendMessage("GameManager", "RestartLevelBtn");
        },
        onError: function(error) {
          // some action on error
        }
      }
    })
  },

  InitializeLang: function() {
    if (window.ysdk) {
      SendMessage('Language', 'SetLanguage', window.ysdk.environment.i18n.lang);
    } else {
      console.error('Yandex SDK не инициализирован');
    }
  },

});