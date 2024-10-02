using System;

namespace Project;

public class User
{
    #region Get - Set
    private string _name;
    public string Name {get {return _name;}}
    private string _pwd;
    private int _elo;
    public int Elo {get {return _elo;}}

    private int _coins;
    public int Coins {get {return _coins;}}

    public string Password{
        get{return _pwd;}
        set{
            // check for changes
            _pwd = value;
        }
    }
    // card logic
    public List<Card> CardStack {get; private set;} // all cards
    public List<Card> Deck {get; private set;} // cards on hand
    #endregion

    # region Constructors
public User(string username, string password){
        this._name = username;
        this._pwd = password;
        this._coins = 50;
        this._elo = 100;
        this.CardStack = new List<Card>();
        this.Deck = [];
    }
    #endregion

    # region Operations

    #region User Mgmt
    public void SetNewPassword(string newPassword){
        this._pwd = newPassword;
    }
    #endregion

    #region Card Mgmt
    public void AddCardToStack(Card card){
        CardStack.Add(card);
    }
    public void AddCardToDeck(Card card){
        if(Deck.Count < 5){
            // add if card is available
            if(CardStack.Contains(card)){
                Deck.Add(card);
            }
            else {
                Console.WriteLine("Card not in CardStack!");
            }
        }
        else {
            Console.WriteLine("Deck is Full!");
        }
    }
    public void RemoveCardFromDeck(Card card){
        if(Deck.Contains(card)){
            Deck.Remove(card);
        }
        else{
            Console.WriteLine("Card is not in Deck!");
        }
    }
    // trade card

    #endregion
    #endregion
}
