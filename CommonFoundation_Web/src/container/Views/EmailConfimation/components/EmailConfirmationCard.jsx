import React, { useEffect } from "react";
import { connect } from "react-redux";
import EmailIcon from "mdi-react/EmailIcon";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Link, useLocation } from "react-router-dom";
import { Card, CardBody, Col, ButtonToolbar } from "reactstrap";
import CheckboxMarkedCircleIcon from "mdi-react/CheckboxMarkedCircleIcon";
import { loginActions } from "../../../../redux/actions";

let serverCall = true;
const useQuery = () => new URLSearchParams(useLocation().search);

const EmailConfirmationCard = (props) => {
  const query = useQuery();
  const queryParam = query.toString();

  useEffect(() => {
    if (serverCall) {
      props.emailVerification(queryParam);
      serverCall = false;
    }
    // eslint-disable-next-line
  }, []);

  return (
    <Col md={12}>
      <Card>
        <CardBody>
          {props.isEmailedVerified ? (
            <div className="email-confirmation">
              <div className="email-confirmation__icon">
                <EmailIcon className="email-confirmation__mail" />
                {props.isAuthenticated ? (
                  <CheckboxMarkedCircleIcon className="email-confirmation__check" />
                ) : (
                  ""
                )}
              </div>
              <h3 className="email-confirmation__title">
                {props.isAuthenticated
                  ? "Your e-mail address has been successfully verified"
                  : "Verifing your Email...."}
              </h3>
              <p className="email-confirmation__sub">
                {props.isAuthenticated
                  ? "Thank you for choosing the Common Foundation"
                  : ""}
              </p>
              <ButtonToolbar className="email-confirmation__buttons">
                {props.isAuthenticated ? (
                  <Link className="btn btn-success" to="/change_password">
                    Create Password
                  </Link>
                ) : (
                  <div className="spinner pl-2">
                    <LoadingIcon />
                  </div>
                )}
              </ButtonToolbar>
            </div>
          ) : (
            <div className="email-confirmation">
              <div className="email-confirmation__icon">
                <EmailIcon className="email-confirmation__mail" />
              </div>
              <h3 className="email-confirmation__title">
                {" "}
                Your Verification Email Link is Expired.
              </h3>
              <p className="email-confirmation__sub"> Contact Admin</p>
            </div>
          )}
        </CardBody>
      </Card>
    </Col>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  isAuthenticated: state.authentication.isAuthenticated,
  isEmailedVerified: state.authentication.isEmailedVerified,
});

const mapDispatchToProps = (dispatch) => ({
  emailVerification: (queryParam) =>
    dispatch(loginActions.emailVerification(queryParam)),
});

// mapping action and store the function via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(EmailConfirmationCard);
